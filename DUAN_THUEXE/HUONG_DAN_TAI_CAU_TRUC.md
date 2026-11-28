# BIZBIKE - Ghi chú tái cấu trúc MVC

Nguồn: DUAN_THUEXE(1).zip do người dùng cung cấp.

## Những gì đã thay đổi

- Gộp DashboardController từ Areas/Admin/Controller/ về Controllers/, bỏ [Area("Admin")], giữ [Authorize(Roles = "Admin")].
- Chuyển Dashboard/Index.cshtml sang Views/Dashboard và _AdminLayout.cshtml sang Views/Shared; cập nhật đường dẫn Layout.
- Đổi các liên kết asp-area="Admin" thành asp-area="" và xóa route Area khỏi Program.cs.
- Sửa cả GET và POST của TaiKhoanController để chuyển hướng /Dashboard không kèm ?area=Admin.
- Sửa Program.cs bị gọi app.Run() hai lần.
- Tách nghiệp vụ tìm/lọc xe, kiểm tra xe trùng lịch, lấy chi tiết và ánh xạ giá từ ThueXeController sang Services/XeService.cs; đăng ký DI AddScoped<XeService>().
- Thêm Views/TaiKhoan/TuChoiTruyCap.cshtml vì Controller có action này nhưng bản ZIP chưa có View tương ứng.

## Không thay đổi

- Không sửa Models, AppDbContext, Entity Framework migration hoặc cấu trúc database.
- Không thay đổi CSS/JS và giao diện trang chủ, đăng nhập, Dashboard.
- Không tạo OrderService, ThanhToanService, HopDongService vì bản ZIP không có các chức năng đặt xe, thanh toán hoặc hợp đồng để tách ra.
- Không tự tạo Controller cho các mục trên menu Admin chưa hiện thực. Một số nút menu có thể dẫn đến 404 cho đến khi các Controller tương ứng được triển khai.
- QuanLyXeController.cs trong bản ZIP chỉ chứa BOM, không có mã C#, nên không có hành vi để di chuyển.
- Views/TaiKhoan/DangNhap.cshtml có nút đăng ký nhưng bản ZIP chưa có Action DangKy hoặc View DangKy.

## Đường dẫn kiểm tra

- /                     Trang chủ
- /ThueXe              Danh sách xe
- /ThueXe/ChiTiet/{id} Chi tiết xe (id thực tế từ database)
- /TaiKhoan/DangNhap   Đăng nhập
- /Dashboard           Dashboard, chỉ tài khoản Admin
- /TaiKhoan/TuChoiTruyCap  Trang từ chối quyền

## Cách kiểm thử trong Visual Studio

1. Mở DUAN_THUEXE.slnx hoặc DUAN_THUEXE/DUAN_THUEXE.csproj.
2. Kiểm tra cấu hình chuỗi kết nối SQL Server trong appsettings (không chia sẻ mật khẩu thật).
3. Build Solution; chạy F5 với HTTPS.
4. Đăng nhập Admin, kiểm tra URL /Dashboard (không có ?area=Admin); thử người dùng thường vào /Dashboard phải bị từ chối.
5. Kiểm tra tìm kiếm, lọc theo giá/loại, ngày thuê, chi tiết xe; so sánh với bản cũ.
6. Kiểm tra Đăng xuất.

## Giới hạn kiểm thử

Môi trường chỉnh sửa này không có lệnh dotnet; chưa thể thực hiện dotnet restore/build hoặc kiểm thử kết nối SQL Server. Thay đổi chưa được xác nhận chạy thực tế. Hãy kiểm thử trên Visual Studio, đặc biệt tính đúng đắn của bộ lọc xe và phân quyền.
