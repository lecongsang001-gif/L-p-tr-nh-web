using DUAN_THUEXE.Models;
using DUAN_THUEXE.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DUAN_THUEXE.Services
{
    public class XeService
    {
        private readonly AppDbContext _context;
        private readonly GiaThueService _giaThue;

        public XeService(AppDbContext context, GiaThueService giaThue)
        {
            _context = context;
            _giaThue = giaThue;
        }

        // Tìm xe theo tên, loại, giá và thời gian thuê
        public List<XeViewModel> TimXe(
            string? tuKhoa, string? loaiXeMay, decimal? giaMax,
            DateTime? tuNgay, DateTime? denNgay)
        {
            var query = _context.Xes
                .Include(x => x.BangGia)
                .Where(x => x.TrangThai == "Sẵn sàng");

            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(x => x.TenXe!.Contains(tuKhoa) || x.TenHang!.Contains(tuKhoa));

            if (!string.IsNullOrWhiteSpace(loaiXeMay))
                query = query.Where(x => x.LoaiXeMay == loaiXeMay);

            if (tuNgay.HasValue && denNgay.HasValue && denNgay > tuNgay)
            {
                query = query.Where(x => !_context.ChiTietDonThues.Any(ct =>
                    ct.MaXe == x.MaXe &&
                    ct.MaDonNavigation.TrangThai != "Đã hủy" &&
                    ct.MaDonNavigation.TrangThai != "Từ chối" &&
                    ct.MaDonNavigation.NgayNhan < denNgay &&
                    ct.MaDonNavigation.NgayTra > tuNgay));
            }

            return query.ToList()
                .Select(TaoXeViewModel)
                .Where(v => v.GiaTheoNgay > 0 && v.GiaTheoTuan > 0 && v.GiaTheoThang > 0)
                .Where(v => !giaMax.HasValue || v.GiaTheoNgay <= giaMax.Value)
                .OrderBy(v => v.GiaTheoNgay)
                .ToList();
        }

        public List<string> LayDanhSachLoaiXe()
        {
            return _context.Xes
                .Where(x => x.LoaiXeMay != null)
                .Select(x => x.LoaiXeMay!)
                .Distinct()
                .ToList();
        }

        // Lấy thông tin xe và tình trạng trống theo khoảng ngày
        public ChiTietXeViewModel? LayChiTietXe(string id, DateTime? tuNgay, DateTime? denNgay)
        {
            var xe = _context.Xes
                .Include(x => x.BangGia)
                .FirstOrDefault(x => x.MaXe == id);

            if (xe == null)
                return null;

            var homNay = DateOnly.FromDateTime(DateTime.Today);
            var gia = xe.BangGia.Where(b => b.ApDungTu <= homNay && (!b.ApDungDen.HasValue || b.ApDungDen >= homNay))
                .OrderByDescending(b => b.ApDungTu).FirstOrDefault();
            bool coChonNgay = tuNgay.HasValue && denNgay.HasValue && denNgay > tuNgay;
            int soNgay = 1;
            bool? conTrong = null;

            if (coChonNgay)
            {
                var tu = tuNgay!.Value;
                var den = denNgay!.Value;
                soNgay = (den - tu).Days;

                bool biTrung = _context.ChiTietDonThues.Any(ct =>
                    ct.MaXe == xe.MaXe &&
                    ct.MaDonNavigation.TrangThai != "Đã hủy" &&
                    ct.MaDonNavigation.TrangThai != "Từ chối" &&
                    ct.MaDonNavigation.NgayNhan < den &&
                    ct.MaDonNavigation.NgayTra > tu);

                conTrong = !biTrung;
            }

            var xeLienQuan = _context.Xes
                .Include(x => x.BangGia)
                .Where(x => x.LoaiXeMay == xe.LoaiXeMay
                         && x.MaXe != xe.MaXe
                         && x.TrangThai == "Sẵn sàng")
                .Take(3)
                .ToList()
                .Select(TaoXeViewModel)
                .ToList();

            return new ChiTietXeViewModel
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
                TongTien = gia != null && gia.GiaTheoNgay > 0 && gia.GiaTheoTuan > 0 && gia.GiaTheoThang > 0 && coChonNgay ? _giaThue.TinhTongTien(soNgay, gia.GiaTheoNgay, gia.GiaTheoTuan, gia.GiaTheoThang) : 0,
                CoGiaHieuLuc = gia != null && gia.GiaTheoNgay > 0 && gia.GiaTheoTuan > 0 && gia.GiaTheoThang > 0,
                ConTrong = conTrong,
                XeLienQuan = xeLienQuan
            };
        }

        private static XeViewModel TaoXeViewModel(Xe x)
        {
            var homNay = DateOnly.FromDateTime(DateTime.Today);
            var gia = x.BangGia.Where(b => b.ApDungTu <= homNay && (!b.ApDungDen.HasValue || b.ApDungDen >= homNay))
                .OrderByDescending(b => b.ApDungTu).FirstOrDefault();
            return new XeViewModel
            {
                MaXe = x.MaXe,
                TenXe = x.TenXe,
                TenHang = x.TenHang,
                LoaiXeMay = x.LoaiXeMay,
                MauSac = x.MauSac,
                HinhAnh = x.HinhAnh,
                GiaTheoNgay = gia?.GiaTheoNgay ?? 0,
                GiaTheoTuan = gia?.GiaTheoTuan ?? 0,
                GiaTheoThang = gia?.GiaTheoThang ?? 0,
                TienCoc = gia?.TienCoc ?? 0
            };
        }
    }
}
