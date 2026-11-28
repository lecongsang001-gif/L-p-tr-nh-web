using System.Diagnostics;
using DUAN_THUEXE.Models;
using DUAN_THUEXE.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DUAN_THUEXE.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var vm = new TrangChuViewModel();

            try
            {
                var xeSanSang = _context.Xes.Where(x => x.TrangThai == "Sẵn sàng");

                vm.SoXe = xeSanSang.Count();
                vm.SoHang = xeSanSang.Select(x => x.TenHang).Distinct().Count();
                vm.SoLuotThue = _context.DonThueXes
                    .Count(d => d.TrangThai != "Đã hủy" && d.TrangThai != "Từ chối");

                // 3 xe nổi bật: lấy 3 xe sẵn sàng đầu tiên, kèm giá mới nhất
                vm.XeNoiBat = xeSanSang
                    .Include(x => x.BangGia)
                    .OrderBy(x => x.MaXe)
                    .Take(3)
                    .ToList()
                    .Select(x =>
                    {
                        var homNay = DateOnly.FromDateTime(DateTime.Today);
                        var gia = x.BangGia
                            .Where(b => b.ApDungTu <= homNay &&
                                (!b.ApDungDen.HasValue || b.ApDungDen.Value >= homNay))
                            .OrderByDescending(b => b.ApDungTu)
                            .FirstOrDefault();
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
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                // Nếu database lỗi, trang chủ vẫn hiển thị (các số sẽ bằng 0).
                // Xem lỗi chi tiết trong cửa sổ Output của Visual Studio.
                Debug.WriteLine(ex);
            }

            return View("Trangchu", vm);
        }

        // Trang chính sách: URL "/Home/Privacy"
        public IActionResult Privacy()
        {
            return View();
        }

        // Trang báo lỗi: Program.cs tự chuyển về đây khi web bị lỗi (khi chạy thật)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}