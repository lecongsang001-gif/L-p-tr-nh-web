using DUAN_THUEXE.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DUAN_THUEXE.Models;

namespace DUAN_THUEXE.Controllers
{
    public class ThueXeController : Controller
    {
        private readonly AppDbContext _context;

        public ThueXeController(AppDbContext context)
        {
            _context = context;
        }
        // DANH SÁCH XE:  /ThueXe
        public IActionResult Index(string? tuKhoa, string? loaiXeMay, decimal? giaMax, DateTime? tuNgay, DateTime? denNgay)
        {
            var query = _context.Xes
                .Include(x => x.BangGia)
                .Where(x => x.TrangThai == "Sẵn sàng");

            // Tìm theo tên xe hoặc hãng
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(x => x.TenXe!.Contains(tuKhoa) || x.TenHang!.Contains(tuKhoa));

            // Lọc theo loại xe
            if (!string.IsNullOrWhiteSpace(loaiXeMay))
                query = query.Where(x => x.LoaiXeMay == loaiXeMay);

            // Loại bỏ xe đã bị đặt trùng khoảng ngày
            if (tuNgay.HasValue && denNgay.HasValue && denNgay > tuNgay)
            {
                query = query.Where(x => !_context.ChiTietDonThues.Any(ct =>
                    ct.MaXe == x.MaXe &&
                    ct.MaDonNavigation.TrangThai != "Đã hủy" &&
                    ct.MaDonNavigation.TrangThai != "Từ chối" &&
                    ct.MaDonNavigation.NgayNhan < denNgay &&
                    ct.MaDonNavigation.NgayTra > tuNgay));
            }

            // Đổi Xe (Model) thành XeViewModel, rồi lọc giá và sắp xếp
            var danhSach = query.ToList()
                .Select(TaoXeViewModel)
                .Where(v => !giaMax.HasValue || v.GiaTheoNgay <= giaMax.Value)
                .OrderBy(v => v.GiaTheoNgay)
                .ToList();

            // Giữ lại giá trị lọc để hiện lại trong form
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.LoaiXeMay = loaiXeMay;
            ViewBag.GiaMax = giaMax;
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");

            // Danh sách loại xe lấy từ database cho dropdown
            ViewBag.DanhSachLoai = _context.Xes
                .Where(x => x.LoaiXeMay != null)
                .Select(x => x.LoaiXeMay!)
                .Distinct()
                .ToList();

            int soNgay = 1;
            if (tuNgay.HasValue && denNgay.HasValue && denNgay > tuNgay)
                soNgay = (denNgay.Value - tuNgay.Value).Days;
            ViewBag.SoNgay = soNgay;

            return View(danhSach);
        }

        // CHI TIẾT MỘT XE:  /ThueXe/ChiTiet/{id}
        public IActionResult ChiTiet(string? id, DateTime? tuNgay, DateTime? denNgay)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            // 1. Lấy xe theo mã, kèm bảng giá
            var xe = _context.Xes
                .Include(x => x.BangGia)
                .FirstOrDefault(x => x.MaXe == id);

            if (xe == null)
                return NotFound();   // mã xe không tồn tại → trang 404

            var gia = xe.BangGia.OrderByDescending(b => b.ApDungTu).FirstOrDefault();

            // 2. Khách đã chọn khoảng ngày hợp lệ chưa?
            bool coChonNgay = tuNgay.HasValue && denNgay.HasValue && denNgay > tuNgay;

            int soNgay = 1;
            bool? conTrong = null;

            if (coChonNgay)
            {
                var tu = tuNgay!.Value;
                var den = denNgay!.Value;

                soNgay = (den - tu).Days;

                // Xe có đơn nào (chưa hủy, chưa bị từ chối) trùng khoảng ngày này không?
                bool biTrung = _context.ChiTietDonThues.Any(ct =>
                    ct.MaXe == xe.MaXe &&
                    ct.MaDonNavigation.TrangThai != "Đã hủy" &&
                    ct.MaDonNavigation.TrangThai != "Từ chối" &&
                    ct.MaDonNavigation.NgayNhan < den &&
                    ct.MaDonNavigation.NgayTra > tu);

                conTrong = !biTrung;
            }

            // 3. Gợi ý tối đa 3 xe cùng loại (trừ chính xe này)
            var xeLienQuan = _context.Xes
                .Include(x => x.BangGia)
                .Where(x => x.LoaiXeMay == xe.LoaiXeMay
                         && x.MaXe != xe.MaXe
                         && x.TrangThai == "Sẵn sàng")
                .Take(3)
                .ToList()
                .Select(TaoXeViewModel)
                .ToList();

            // 4. Đóng gói vào ViewModel gửi sang View
            var vm = new ChiTietXeViewModel
            {
                MaXe = xe.MaXe,
                TenXe = xe.TenXe,
                TenHang = xe.TenHang,
                LoaiXeMay = xe.LoaiXeMay,
                PhanKhoi = xe.PhanKhoi,
                NamSanXuat = xe.NamSanXuat,
                MauSac = xe.MauSac,
                HinhAnh = xe.HinhAnh,
                MoTa = xe.MoTa,
                SanSangChoThue = xe.TrangThai == "Sẵn sàng",

                GiaTheoNgay = gia?.GiaTheoNgay ?? 0,
                GiaTheoTuan = gia?.GiaTheoTuan ?? 0,
                GiaTheoThang = gia?.GiaTheoThang ?? 0,
                TienCoc = gia?.TienCoc ?? 0,

                TuNgay = coChonNgay ? tuNgay : null,
                DenNgay = coChonNgay ? denNgay : null,
                SoNgay = soNgay,
                ConTrong = conTrong,

                XeLienQuan = xeLienQuan
            };

            return View(vm);
        }
        private static XeViewModel TaoXeViewModel(Xe x)
        {
            var gia = x.BangGia.OrderByDescending(b => b.ApDungTu).FirstOrDefault();
            return new XeViewModel
            {
                MaXe = x.MaXe,
                TenXe = x.TenXe,
                TenHang = x.TenHang,
                LoaiXeMay = x.LoaiXeMay,
                MauSac = x.MauSac,
                HinhAnh = x.HinhAnh,
                GiaTheoNgay = gia?.GiaTheoNgay ?? 0,
                TienCoc = gia?.TienCoc ?? 0
            };
        }
    }
}
