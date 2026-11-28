using DUAN_THUEXE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DUAN_THUEXE.Data
{
    public static class AdminSeeder
    {
        public static async Task TaoAdmin(
            AppDbContext context,
            IPasswordHasher<TaiKhoan> passwordHasher,
            string matKhau)
        {
            bool daCoAdmin = await context.TaiKhoans //Kiểm tra Admin đã tồn tại chưa:
                .AnyAsync(t => t.MaVaiTro == "VT01");

            if (daCoAdmin)
            {
                return;
            }

            var admin = new TaiKhoan
            {
                TenDangNhap = "vuongvuive12",
                MaVaiTro = "VT01",
                TrangThai = true,
                NgayTao = DateTime.Now
            };

            admin.MatKhau = passwordHasher.HashPassword( //Băm mật khẩu:
                admin, matKhau);

            context.TaiKhoans.Add(admin);

            await context.SaveChangesAsync();
        }
    }
}