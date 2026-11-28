using DUAN_THUEXE.Models;
using DUAN_THUEXE.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DUAN_THUEXE.Services
{
    public class TaiKhoanService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<TaiKhoan> _passwordHasher;

        public TaiKhoanService(
            AppDbContext context,
            IPasswordHasher<TaiKhoan> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Xử lý đăng nhập
        public async Task<(TaiKhoan? TaiKhoan, string? VaiTro, string? Loi)>
            DangNhapAsync(DangNhapViewModel model)
        {
            // Tìm tài khoản
            var taiKhoan = await _context.TaiKhoans
                .FirstOrDefaultAsync(t =>
                    t.TenDangNhap == model.TenDangNhap);

            if (taiKhoan == null || !taiKhoan.TrangThai)
            {
                return (null, null,
                    "Tên đăng nhập hoặc mật khẩu không đúng");
            }

            // Kiểm tra mật khẩu
            PasswordVerificationResult ketQua;

            try
            {
                ketQua = _passwordHasher.VerifyHashedPassword(
                    taiKhoan,
                    taiKhoan.MatKhau,
                    model.MatKhau);
            }
            catch (FormatException)
            {
                ketQua = PasswordVerificationResult.Failed;
            }

            if (ketQua == PasswordVerificationResult.Failed)
            {
                return (null, null,
                    "Tên đăng nhập hoặc mật khẩu không đúng");
            }

            // Xác định vai trò
            string vaiTro;

            if (taiKhoan.MaVaiTro == "VT01")
            {
                vaiTro = "Admin";
            }
            else if (taiKhoan.MaVaiTro == "VT02")
            {
                vaiTro = "KhachHang";
            }
            else
            {
                return (null, null,
                    "Tài khoản chưa được cấp quyền truy cập");
            }

            // Cập nhật mã băm nếu cần
            if (ketQua == PasswordVerificationResult.SuccessRehashNeeded)
            {
                taiKhoan.MatKhau = _passwordHasher.HashPassword(
                    taiKhoan, model.MatKhau);

                await _context.SaveChangesAsync();
            }

            return (taiKhoan, vaiTro, null);
        }

        // Xử lý đăng ký
        public async Task<string?> DangKyAsync(DangKyViewModel model)
        {
            // Kiểm tra tên đăng nhập
            if (await _context.TaiKhoans.AnyAsync(t =>
                t.TenDangNhap == model.TenDangNhap))
            {
                return "Tên đăng nhập đã tồn tại";
            }

            // Kiểm tra số điện thoại
            if (await _context.KhachHangs.AnyAsync(k =>
                k.Sdt == model.Sdt))
            {
                return "Số điện thoại đã được sử dụng";
            }

            // Kiểm tra CCCD
            if (await _context.KhachHangs.AnyAsync(k =>
                k.Cccd == model.Cccd))
            {
                return "CCCD đã được sử dụng";
            }

            // Tạo tài khoản
            var taiKhoan = new TaiKhoan
            {
                TenDangNhap = model.TenDangNhap,
                MaVaiTro = "VT02",
                TrangThai = true,
                NgayTao = DateTime.Now
            };

            // Băm mật khẩu
            taiKhoan.MatKhau = _passwordHasher.HashPassword(
                taiKhoan, model.MatKhau);

            // Tạo thông tin khách hàng
            var khachHang = new KhachHang
            {
                MaKhachHang = "KH" +
                    Guid.NewGuid().ToString("N").Substring(0, 18),

                HoTen = model.HoTen,
                Sdt = model.Sdt,
                Cccd = model.Cccd,
                Email = model.Email,
                CapDoVip = "Thường",
                Gplx = false,

                MaTaiKhoanNavigation = taiKhoan
            };

            // Thêm dữ liệu
            _context.TaiKhoans.Add(taiKhoan);
            _context.KhachHangs.Add(khachHang);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "Đăng ký thất bại. Vui lòng kiểm tra lại thông tin";
            }

            return null;
        }
    }
}