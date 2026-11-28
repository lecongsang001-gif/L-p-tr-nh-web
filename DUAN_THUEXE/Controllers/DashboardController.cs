using DUAN_THUEXE.Models;
using DUAN_THUEXE.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace DUAN_THUEXE.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel();

            model.TongXe = await _context.Xes.CountAsync();

            model.XeSanSang = await _context.Xes
                .CountAsync(x => x.TrangThai == "Sẵn sàng");

            model.XeDangThue = await _context.Xes
                .CountAsync(x => x.TrangThai == "Đang thuê");

            model.TongKhachHang = await _context.KhachHangs.CountAsync();

            model.TongDonThue = await _context.DonThueXes.CountAsync();

            model.DonChoXacNhan = await _context.DonThueXes
                .CountAsync(d => d.TrangThai == "Chờ xác nhận");

            model.TongHopDong = await _context.HopDongs.CountAsync();

            model.DonGanDay = await _context.DonThueXes
                .AsNoTracking()
                .OrderByDescending(d => d.NgayDat)
                .Take(5)
                .Select(d => new DonThueGanDayViewModel
                {
                    MaDon = d.MaDon,
                    MaKhachHang = d.MaKhachHang,
                    NgayDat = d.NgayDat,
                    TrangThai = d.TrangThai
                })
                .ToListAsync();

            return View(model);
        }
    }
}