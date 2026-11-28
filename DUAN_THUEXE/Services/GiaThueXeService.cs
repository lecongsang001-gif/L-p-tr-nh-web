using System;

namespace DUAN_THUEXE.Services;

/// <summary>
/// Quy tắc tính giá dùng CHUNG cho cả trang khách hàng và đơn thuê sau này.
/// Luôn sử dụng giá đã lưu trong BangGia, KHÔNG tự giảm lần nữa.
/// </summary>
public class GiaThueService
{
    // Chính sách mặc định GỢI Ý cho Admin, không ghi đè giá nhập tay.
    public (decimal GiaTuan, decimal GiaThang, decimal TienCoc) GoiYGia(decimal giaNgay)
    {
        if (giaNgay <= 0) throw new ArgumentOutOfRangeException(nameof(giaNgay));
        return (Math.Round(giaNgay * 7m * 0.95m, 0, MidpointRounding.AwayFromZero),
                Math.Round(giaNgay * 30m * 0.90m, 0, MidpointRounding.AwayFromZero),
                Math.Round(giaNgay * 3m, 0, MidpointRounding.AwayFromZero));
    }

    // Tìm cách ghép các gói 1/7/30 ngày có tổng giá thấp nhất.
    // Ví dụ 10 ngày: có thể 1 tuần + 3 ngày, hoặc 10 ngày lẻ.
    // Giá tuần và tháng được Admin lưu sẵn, bao gồm ưu đãi nếu có.
    public decimal TinhTongTien(int soNgay, decimal giaNgay, decimal giaTuan, decimal giaThang)
    {
        if (soNgay < 1 || soNgay > 365)
            throw new ArgumentOutOfRangeException(nameof(soNgay), "Thời gian thuê phải từ 1 đến 3650 ngày.");
        if (giaNgay <= 0 || giaTuan <= 0 || giaThang <= 0)
            throw new ArgumentException("Bảng giá thuê không hợp lệ.");

        var tong = new decimal[soNgay + 1];
        for (int i = 1; i <= soNgay; i++)
        {
            decimal thapNhat = tong[i - 1] + giaNgay;
            if (i >= 7) thapNhat = Math.Min(thapNhat, tong[i - 7] + giaTuan);
            if (i >= 30) thapNhat = Math.Min(thapNhat, tong[i - 30] + giaThang);
            tong[i] = thapNhat;
        }
        return tong[soNgay];
    }
}
