namespace DUAN_THUEXE.ViewModels
{
    // Gói dữ liệu dành riêng cho trang CHI TIẾT một chiếc xe.
    // Nhiều thông tin hơn XeViewModel (dùng cho thẻ xe ở danh sách).
    public class ChiTietXeViewModel
    {
        // Thông tin xe
        public string MaXe { get; set; } = "";
        public string? TenXe { get; set; }
        public string? TenHang { get; set; }
        public string? LoaiXeMay { get; set; }
        public short PhanKhoi { get; set; }
        public short? NamSanXuat { get; set; }
        public string? MauSac { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }

        // Xe có đang được phép cho thuê không (TrangThai == "Sẵn sàng")
        public bool SanSangChoThue { get; set; }

        // Giá thuê
        public decimal GiaTheoNgay { get; set; }
        public decimal GiaTheoTuan { get; set; }
        public decimal GiaTheoThang { get; set; }
        public decimal TienCoc { get; set; }

        // Thời gian khách đang chọn (có thể chưa chọn)
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public int SoNgay { get; set; } = 1;

        // null  = khách chưa chọn ngày hợp lệ
        // true  = xe còn trống trong khoảng ngày đã chọn
        // false = xe đã có người đặt trong khoảng ngày đã chọn
        public bool? ConTrong { get; set; }

        // Tổng tiền thuê dự kiến (tự tính, không cần lưu)
        public decimal TongTien { get; set; }
        public bool CoGiaHieuLuc { get; set; }

        // Gợi ý các xe cùng loại
        public List<XeViewModel> XeLienQuan { get; set; } = new();
    }
}