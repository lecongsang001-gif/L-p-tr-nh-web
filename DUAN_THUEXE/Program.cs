using Microsoft.EntityFrameworkCore;
using DUAN_THUEXE.Models;
using DUAN_THUEXE.Data;
using DUAN_THUEXE.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
// Đăng ký các Service

var builder = WebApplication.CreateBuilder(args);

// Đăng ký MVC
builder.Services.AddControllersWithViews();

// Kết nối SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Đăng ký xác thực bằng Cookie
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Đường dẫn đến trang đăng nhập
        options.LoginPath = "/TaiKhoan/DangNhap";

        // Trang hiển thị khi không có quyền truy cập
        options.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";

        // Thời gian tồn tại của Cookie
        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        // JavaScript không thể đọc Cookie
        options.Cookie.HttpOnly = true;

        // Chỉ gửi Cookie qua HTTPS
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

        // Hạn chế gửi Cookie trong yêu cầu từ website khác
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// Xử lý tìm kiếm xe và kiểm tra lịch thuê
builder.Services.AddScoped<XeService>();
// xử lý đăng nhập và đăng ký 
builder.Services.AddScoped<TaiKhoanService>();
// Đăng ký dịch vụ phân quyền
builder.Services.AddAuthorization();
// Service dành cho Admin quản lý xe
builder.Services.AddScoped<QuanLyXeService>();
// Xử lý Giá thuê thay đổi 
builder.Services.AddScoped<GiaThueService>();

// Đăng ký dịch vụ băm và kiểm tra mật khẩu
builder.Services.AddScoped<
    IPasswordHasher<TaiKhoan>,
    PasswordHasher<TaiKhoan>>();

var app = builder.Build();

// Tạo tài khoản Admin đầu tiên khi chạy Development
if (app.Environment.IsDevelopment())
{
    // Lấy mật khẩu Admin từ User Secrets
    string? matKhauAdmin =
        builder.Configuration["BootstrapAdminPassword"];

    if (!string.IsNullOrWhiteSpace(matKhauAdmin))
    {
        // Tạo phạm vi để sử dụng DbContext
        using var scope = app.Services.CreateScope();

        // Lấy DbContext để thao tác database
        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        // Lấy dịch vụ băm mật khẩu
        var passwordHasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<TaiKhoan>>();

        // Gọi hàm tạo Admin nếu chưa tồn tại
        await AdminSeeder.TaoAdmin(
            context,
            passwordHasher,
            matKhauAdmin);
    }
}

// Cấu hình xử lý lỗi khi không ở môi trường Development
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // Tăng cường bảo mật kết nối HTTPS
    app.UseHsts();
}

// Chuyển HTTP sang HTTPS
app.UseHttpsRedirection();

// Cho phép sử dụng các file CSS, JS và hình ảnh
app.UseStaticFiles();

// Xác định đường dẫn của yêu cầu
app.UseRouting();

// Xác định người dùng đã đăng nhập hay chưa
app.UseAuthentication();

// Kiểm tra quyền truy cập của người dùng
app.UseAuthorization();

// Route dành cho khách hàng
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"

    // Đăng ký các Service

);

// Chạy website
app.Run();