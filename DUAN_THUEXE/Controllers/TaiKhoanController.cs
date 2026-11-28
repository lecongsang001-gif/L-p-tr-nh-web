using DUAN_THUEXE.Services;
using DUAN_THUEXE.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace DUAN_THUEXE.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly TaiKhoanService _taiKhoanService;

        public TaiKhoanController(TaiKhoanService taiKhoanService)
        {
            _taiKhoanService = taiKhoanService;
        }

        // Hiển thị trang đăng nhập
        [HttpGet]
        [AllowAnonymous]
        public IActionResult DangNhap()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Dashboard");
                }

                return RedirectToAction("Index", "Home");
            }

            return View(new DangNhapViewModel());
        }

        // Xử lý yêu cầu đăng nhập
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(
            DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Gọi Service kiểm tra tài khoản
            var (taiKhoan, vaiTro, loi) =
                await _taiKhoanService.DangNhapAsync(model);

            if (loi != null || taiKhoan == null || vaiTro == null)
            {
                ModelState.AddModelError("",
                    loi ?? "Đăng nhập thất bại");

                return View(model);
            }

            // Tạo thông tin người dùng
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    taiKhoan.MaTaiKhoan.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    taiKhoan.TenDangNhap),

                new Claim(
                    ClaimTypes.Role,
                    vaiTro)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Tạo Cookie đăng nhập
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2)
                });

            // Chuyển trang theo vai trò
            if (vaiTro == "Admin")
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return RedirectToAction("Index", "Home");
        }

        // Hiển thị trang đăng ký
        [HttpGet]
        [AllowAnonymous]
        public IActionResult DangKy()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new DangKyViewModel());
        }

        // Xử lý yêu cầu đăng ký
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(
            DangKyViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Gọi Service đăng ký tài khoản
            var loi = await _taiKhoanService.DangKyAsync(model);

            if (loi != null)
            {
                ModelState.AddModelError("", loi);
                return View(model);
            }

            TempData["ThongBao"] =
                "Đăng ký thành công. Vui lòng đăng nhập!";

            return RedirectToAction("DangNhap");
        }

        // Đăng xuất
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
        }

        // Từ chối truy cập
        [HttpGet]
        public IActionResult TuChoiTruyCap()
        {
            return View();
        }
    }
}