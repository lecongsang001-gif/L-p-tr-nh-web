namespace DUAN_THUEXE.ViewModels
{
    // Dữ liệu cho trang chủ: vài con số thống kê + các xe nổi bật
    public class TrangChuViewModel
    {
        public int SoXe { get; set; }          // số xe đang sẵn sàng cho thuê
        public int SoHang { get; set; }        // số hãng xe
        public int SoLuotThue { get; set; }    // số đơn đặt xe (không tính đơn đã hủy / bị từ chối)

        public List<XeViewModel> XeNoiBat { get; set; } = new();
    }
}