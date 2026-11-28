using DUAN_THUEXE.Models;
using DUAN_THUEXE.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DUAN_THUEXE.Services;

public class QuanLyXeService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;
    private static readonly string[] TrangThaiHopLe = { "Sẵn sàng", "Bảo dưỡng", "Ngừng cho thuê", "Đang thuê" };
    private const int KichThuocTrang = 10;

    public QuanLyXeService(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<QuanLyXeDanhSachViewModel> LayDanhSachAsync(string? tuKhoa, string? trangThai, int trang)
    {
        trang = Math.Max(1, trang);
        var query = _db.Xes.AsNoTracking().AsQueryable();
        tuKhoa = tuKhoa?.Trim();
        if (!string.IsNullOrWhiteSpace(tuKhoa))
            query = query.Where(x => x.MaXe.Contains(tuKhoa) || x.TenXe.Contains(tuKhoa)
                || x.BienSo.Contains(tuKhoa) || x.TenHang.Contains(tuKhoa));
        if (!string.IsNullOrWhiteSpace(trangThai))
            query = query.Where(x => x.TrangThai == trangThai);

        int tong = await query.CountAsync();
        int tongTrang = (int)Math.Ceiling(tong / (double)KichThuocTrang);
        trang = Math.Min(trang, Math.Max(1, tongTrang));
        var homNay = DateOnly.FromDateTime(DateTime.Today);
        var ds = await query.OrderBy(x => x.MaXe).Skip((trang - 1) * KichThuocTrang)
            .Take(KichThuocTrang)
            .Select(x => new QuanLyXeDongViewModel
            {
                MaXe = x.MaXe,
                TenXe = x.TenXe,
                BienSo = x.BienSo,
                TenHang = x.TenHang,
                LoaiXeMay = x.LoaiXeMay,
                TrangThai = x.TrangThai,
                HinhAnh = x.HinhAnh,
                GiaTheoNgay = x.BangGia
                    .Where(g => g.ApDungTu <= homNay && (!g.ApDungDen.HasValue || g.ApDungDen >= homNay))
                    .OrderByDescending(g => g.ApDungTu)
                    .Select(g => (decimal?)g.GiaTheoNgay).FirstOrDefault()
            }).ToListAsync();
        // Thẻ thống kê luôn tính trên toàn bộ kho xe, không phụ thuộc bộ lọc.
        var thongKe = await _db.Xes.AsNoTracking()
            .GroupBy(x => x.TrangThai)
            .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
            .ToListAsync();
        int Dem(string tt) => thongKe.FirstOrDefault(x => x.TrangThai == tt)?.SoLuong ?? 0;
        return new QuanLyXeDanhSachViewModel
        {
            TongTatCa = thongKe.Sum(x => x.SoLuong),
            SoSanSang = Dem("Sẵn sàng"),
            SoDangThue = Dem("Đang thuê"),
            SoBaoDuong = Dem("Bảo dưỡng"),
            SoNgung = Dem("Ngừng cho thuê"),
            TuKhoa = tuKhoa,
            TrangThai = trangThai,
            Trang = trang,
            TongTrang = tongTrang,
            TongXe = tong,
            DanhSach = ds
        };
    }

    public async Task<QuanLyXeFormViewModel?> LayDeSuaAsync(string maXe)
    {
        var xe = await _db.Xes.AsNoTracking().Include(x => x.BangGia)
            .FirstOrDefaultAsync(x => x.MaXe == maXe);
        if (xe == null) return null;
        var homNay = DateOnly.FromDateTime(DateTime.Today);
        var gia = xe.BangGia.Where(g => g.ApDungTu <= homNay && (!g.ApDungDen.HasValue || g.ApDungDen >= homNay))
            .OrderByDescending(g => g.ApDungTu).FirstOrDefault();
        return new QuanLyXeFormViewModel
        {
            MaXe = xe.MaXe,
            BienSo = xe.BienSo,
            TenXe = xe.TenXe,
            TenHang = xe.TenHang,
            LoaiXeMay = xe.LoaiXeMay,
            PhanKhoi = xe.PhanKhoi,
            NamSanXuat = xe.NamSanXuat,
            MauSac = xe.MauSac,
            MoTa = xe.MoTa,
            TrangThai = xe.TrangThai,
            HinhAnhHienTai = xe.HinhAnh,
            GiaTheoNgay = gia?.GiaTheoNgay ?? 0,
            GiaTheoTuan = gia?.GiaTheoTuan ?? 0,
            GiaTheoThang = gia?.GiaTheoThang ?? 0,
            TienCoc = gia?.TienCoc ?? 0
        };
    }

    // GiaTheoTuan/Thang/TienCoc được nhận từ biểu mẫu và lưu nguyên giá Admin đã duyệt.
    // JavaScript chỉ gợi ý các giá; Service KHÔNG ghi đè các giá Admin sửa tay.
    public async Task<(bool ThanhCong, string ThongBao)> ThemAsync(QuanLyXeFormViewModel vm)
    {
        ChuanHoa(vm);
        var loi = KiemTraNghiepVu(vm, true);
        if (loi != null) return (false, loi);
        if (await _db.Xes.AnyAsync(x => x.MaXe == vm.MaXe)) return (false, "Mã xe đã tồn tại.");
        if (await _db.Xes.AnyAsync(x => x.BienSo == vm.BienSo)) return (false, "Biển số đã tồn tại.");

        string? anhDaTai = null;
        try
        {
            anhDaTai = await LuuAnhAsync(vm.AnhMoi);
            var xe = new Xe
            {
                MaXe = vm.MaXe,
                BienSo = vm.BienSo,
                TenXe = vm.TenXe,
                TenHang = vm.TenHang,
                LoaiXeMay = vm.LoaiXeMay,
                PhanKhoi = vm.PhanKhoi,
                NamSanXuat = vm.NamSanXuat,
                MauSac = vm.MauSac,
                MoTa = vm.MoTa,
                TrangThai = vm.TrangThai,
                HinhAnh = anhDaTai,
                BangGia = new List<BangGium>
                {
                    new() { GiaTheoNgay = vm.GiaTheoNgay, GiaTheoTuan = vm.GiaTheoTuan,
                        GiaTheoThang = vm.GiaTheoThang, TienCoc = vm.TienCoc,
                        ApDungTu = DateOnly.FromDateTime(DateTime.Today) }
                }
            };
            _db.Xes.Add(xe);
            await _db.SaveChangesAsync();
            return (true, "Đã thêm xe thành công.");
        }
        catch (DbUpdateException)
        {
            XoaAnhNeuMoi(anhDaTai);
            return (false, "Không thể lưu xe. Hãy kiểm tra mã xe, biển số và dữ liệu nhập.");
        }
        catch
        {
            XoaAnhNeuMoi(anhDaTai);
            throw;
        }
    }

    public async Task<(bool ThanhCong, string ThongBao)> SuaAsync(string maXe, QuanLyXeFormViewModel vm)
    {
        ChuanHoa(vm);
        var loi = KiemTraNghiepVu(vm, false);
        if (loi != null) return (false, loi);
        var xe = await _db.Xes.Include(x => x.BangGia).FirstOrDefaultAsync(x => x.MaXe == maXe);
        if (xe == null) return (false, "Không tìm thấy xe.");
        if (await _db.Xes.AnyAsync(x => x.BienSo == vm.BienSo && x.MaXe != maXe))
            return (false, "Biển số đã được sử dụng bởi xe khác.");

        // Không đổi trạng thái xe đang thuê bằng tay; nghiệp vụ giao/trả xe sẽ quản lý sau.
        if (xe.TrangThai == "Đang thuê" && vm.TrangThai != "Đang thuê")
            return (false, "Xe đang thuê: hãy hoàn tất quy trình trả xe trước khi đổi trạng thái.");
        if (xe.TrangThai != "Đang thuê" && vm.TrangThai == "Đang thuê")
            return (false, "Trạng thái Đang thuê phải được cập nhật qua quy trình bàn giao xe.");
        if (vm.TrangThai == "Ngừng cho thuê" && xe.TrangThai != "Ngừng cho thuê"
            && await CoDonConHieuLucAsync(maXe))
            return (false, "Xe có đơn thuê còn hiệu lực. Hãy xử lý đơn trước khi ngừng cho thuê.");

        string? anhDaTai = null;
        try
        {
            anhDaTai = await LuuAnhAsync(vm.AnhMoi);
            xe.BienSo = vm.BienSo;
            xe.TenXe = vm.TenXe;
            xe.TenHang = vm.TenHang;
            xe.LoaiXeMay = vm.LoaiXeMay;
            xe.PhanKhoi = vm.PhanKhoi;
            xe.NamSanXuat = vm.NamSanXuat;
            xe.MauSac = vm.MauSac;
            xe.MoTa = vm.MoTa;
            xe.TrangThai = vm.TrangThai;
            if (anhDaTai != null) xe.HinhAnh = anhDaTai;

            // Bản CRUD hiện tại cập nhật GIÁ ĐANG ÁP DỤNG; quản lý lịch sử giá triển khai riêng ở QuanLyGia.
            var homNay = DateOnly.FromDateTime(DateTime.Today);
            var gia = xe.BangGia.Where(g => g.ApDungTu <= homNay && (!g.ApDungDen.HasValue || g.ApDungDen >= homNay))
                .OrderByDescending(g => g.ApDungTu).FirstOrDefault();
            if (gia == null)
            {
                xe.BangGia.Add(new BangGium
                {
                    MaXe = xe.MaXe,
                    GiaTheoNgay = vm.GiaTheoNgay,
                    GiaTheoTuan = vm.GiaTheoTuan,
                    GiaTheoThang = vm.GiaTheoThang,
                    TienCoc = vm.TienCoc,
                    ApDungTu = homNay
                });
            }
            else
            {
                gia.GiaTheoNgay = vm.GiaTheoNgay;
                gia.GiaTheoTuan = vm.GiaTheoTuan;
                gia.GiaTheoThang = vm.GiaTheoThang;
                gia.TienCoc = vm.TienCoc;
            }
            await _db.SaveChangesAsync();
            return (true, "Đã cập nhật xe thành công.");
        }
        catch (DbUpdateException)
        {
            XoaAnhNeuMoi(anhDaTai);
            return (false, "Không thể cập nhật. Hãy kiểm tra các dữ liệu nhập.");
        }
        catch
        {
            XoaAnhNeuMoi(anhDaTai);
            throw;
        }
    }

    public async Task<(bool ThanhCong, string ThongBao)> NgungChoThueAsync(string maXe)
    {
        var xe = await _db.Xes.FirstOrDefaultAsync(x => x.MaXe == maXe);
        if (xe == null) return (false, "Không tìm thấy xe.");
        if (xe.TrangThai == "Đang thuê") return (false, "Xe đang thuê, không thể ngừng cho thuê ngay.");

        // Chặn ngừng cho thuê khi có đơn tương lai/đang hiệu lực chưa hủy, từ chối hoặc hoàn tất.
        if (await CoDonConHieuLucAsync(maXe))
            return (false, "Xe có đơn thuê còn hiệu lực. Hãy xử lý đơn trước khi ngừng cho thuê.");
        xe.TrangThai = "Ngừng cho thuê";
        await _db.SaveChangesAsync();
        return (true, "Đã ngừng cho thuê xe. Dữ liệu lịch sử vẫn được giữ nguyên.");
    }

    // Khôi phục xe ngừng cho thuê; không cho thao tác với xe đang thuê.
    public async Task<(bool ThanhCong, string ThongBao)> MoLaiChoThueAsync(string maXe)
    {
        var xe = await _db.Xes.FirstOrDefaultAsync(x => x.MaXe == maXe);
        if (xe == null) return (false, "Không tìm thấy xe.");
        if (xe.TrangThai != "Ngừng cho thuê")
            return (false, "Chỉ mở lại được xe đang ngừng cho thuê.");
        // Mở lại trạng thái không đồng nghĩa xác nhận tình trạng kỹ thuật thực tế.
        xe.TrangThai = "Sẵn sàng";
        await _db.SaveChangesAsync();
        return (true, "Đã mở lại cho thuê. Hãy xác nhận tình trạng kỹ thuật của xe.");
    }

    private Task<bool> CoDonConHieuLucAsync(string maXe)
    {
        var homNay = DateTime.Today;
        return _db.ChiTietDonThues.AnyAsync(ct => ct.MaXe == maXe
            && ct.MaDonNavigation.NgayTra > homNay
            && ct.MaDonNavigation.TrangThai != "Đã hủy"
            && ct.MaDonNavigation.TrangThai != "Từ chối"
            && ct.MaDonNavigation.TrangThai != "Hoàn tất");
    }

    private static void ChuanHoa(QuanLyXeFormViewModel vm)
    {
        vm.MaXe = vm.MaXe.Trim();
        vm.BienSo = vm.BienSo.Trim().ToUpperInvariant();
        vm.TenXe = vm.TenXe.Trim();
        vm.TenHang = vm.TenHang.Trim();
        vm.LoaiXeMay = vm.LoaiXeMay.Trim();
        vm.MauSac = vm.MauSac?.Trim();
        vm.MoTa = vm.MoTa?.Trim();
    }

    private static string? KiemTraNghiepVu(QuanLyXeFormViewModel vm, bool laThem)
    {
        if (!TrangThaiHopLe.Contains(vm.TrangThai)) return "Trạng thái không hợp lệ.";
        if (laThem && vm.TrangThai == "Đang thuê") return "Xe mới không thể đặt trạng thái Đang thuê.";
        if (vm.NamSanXuat.HasValue && vm.NamSanXuat > DateTime.Today.Year + 1) return "Năm sản xuất không hợp lệ.";
        if (vm.GiaTheoNgay <= 0 || vm.GiaTheoTuan <= 0 || vm.GiaTheoThang <= 0)
            return "Giá thuê ngày, tuần, tháng phải lớn hơn 0.";
        if (vm.TienCoc < 0) return "Tiền cọc không được âm.";
        return null;
    }

    private async Task<string?> LuuAnhAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;
        if (file.Length > 5 * 1024 * 1024) throw new InvalidDataException("Ảnh không được vượt quá 5MB.");
        var duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (duoi is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            throw new InvalidDataException("Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP.");
        // Kiểm tra chữ ký file, không tin hoàn toàn vào đuôi file/MIME phía trình duyệt.
        await using (var stream = file.OpenReadStream())
        {
            var header = new byte[12];
            var read = await stream.ReadAsync(header.AsMemory(0, 12));
            bool jpg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            bool png = read >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            bool webp = read >= 12 && System.Text.Encoding.ASCII.GetString(header, 0, 4) == "RIFF"
                && System.Text.Encoding.ASCII.GetString(header, 8, 4) == "WEBP";
            if (duoi is ".jpg" or ".jpeg" ? !jpg : duoi == ".png" ? !png : !webp)
                throw new InvalidDataException("Nội dung file không đúng định dạng ảnh đã chọn.");
        }
        string folder = Path.Combine(_env.WebRootPath, "images", "xe");
        Directory.CreateDirectory(folder);
        string tenFile = $"{Guid.NewGuid():N}{duoi}";
        await using var dich = new FileStream(Path.Combine(folder, tenFile), FileMode.CreateNew);
        await file.CopyToAsync(dich);
        return "/images/xe/" + tenFile;
    }

    private void XoaAnhNeuMoi(string? duongDan)
    {
        if (string.IsNullOrWhiteSpace(duongDan) || !duongDan.StartsWith("/images/xe/")) return;
        var ten = Path.GetFileName(duongDan);
        var path = Path.Combine(_env.WebRootPath, "images", "xe", ten);
        if (File.Exists(path)) File.Delete(path);
    }
}
