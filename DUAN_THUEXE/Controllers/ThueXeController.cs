using DUAN_THUEXE.Services;
using Microsoft.AspNetCore.Mvc;

namespace DUAN_THUEXE.Controllers
{
    public class ThueXeController : Controller
    {
        private readonly XeService _xeService;

        public ThueXeController(XeService xeService)
        {
            _xeService = xeService;
        }

        // Danh sách xe: /ThueXe
        public IActionResult Index(string? tuKhoa, string? loaiXeMay,
            decimal? giaMax, DateTime? tuNgay, DateTime? denNgay)
        {
            var danhSach = _xeService.TimXe(tuKhoa, loaiXeMay, giaMax, tuNgay, denNgay);

            // Giữ giá trị đã chọn khi tải lại bộ lọc
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.LoaiXeMay = loaiXeMay;
            ViewBag.GiaMax = giaMax;
            ViewBag.TuNgay = tuNgay?.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = denNgay?.ToString("yyyy-MM-dd");
            ViewBag.DanhSachLoai = _xeService.LayDanhSachLoaiXe();

            int soNgay = 1;
            if (tuNgay.HasValue && denNgay.HasValue && denNgay > tuNgay)
                soNgay = (denNgay.Value - tuNgay.Value).Days;
            ViewBag.SoNgay = soNgay;

            return View(danhSach);
        }

        // Chi tiết xe: /ThueXe/ChiTiet/{id}
        public IActionResult ChiTiet(string? id, DateTime? tuNgay, DateTime? denNgay)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var xe = _xeService.LayChiTietXe(id, tuNgay, denNgay);
            if (xe == null)
                return NotFound();

            return View(xe);
        }
    }
}
