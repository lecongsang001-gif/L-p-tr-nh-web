using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DUAN_THUEXE.ViewModels;

public class QuanLyXeDanhSachViewModel
{
    public string? TuKhoa { get; set; }
    public string? TrangThai { get; set; }
    public int Trang { get; set; } = 1;
    public int TongTrang { get; set; }
    public int TongXe { get; set; }
    public int TongTatCa { get; set; }
    public int SoSanSang { get; set; }
    public int SoDangThue { get; set; }
    public int SoBaoDuong { get; set; }
    public int SoNgung { get; set; }
    public List<QuanLyXeDongViewModel> DanhSach { get; set; } = new();
}

public class QuanLyXeDongViewModel
{
    public string MaXe { get; set; } = "";
    public string TenXe { get; set; } = "";
    public string BienSo { get; set; } = "";
    public string TenHang { get; set; } = "";
    public string LoaiXeMay { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string? HinhAnh { get; set; }
    public decimal? GiaTheoNgay { get; set; }
}

public class QuanLyXeFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập mã xe")]
    [StringLength(20, ErrorMessage = "Mã xe tối đa 20 ký tự")]
    [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Mã xe chỉ chứa chữ không dấu, số, _ hoặc -")]
    [Display(Name = "Mã xe")]
    public string MaXe { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập biển số")]
    [StringLength(15)]
    [Display(Name = "Biển số")]
    public string BienSo { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập tên xe")]
    [StringLength(100)]
    [Display(Name = "Tên xe")]
    public string TenXe { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập hãng xe")]
    [StringLength(50)]
    [Display(Name = "Hãng xe")]
    public string TenHang { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn loại xe")]
    [StringLength(50)]
    [Display(Name = "Loại xe")]
    public string LoaiXeMay { get; set; } = "";

    [Range(1, 3000, ErrorMessage = "Phân khối phải từ 1 đến 3000")]
    [Display(Name = "Phân khối (cc)")]
    public short PhanKhoi { get; set; }

    [Range(1900, 2100, ErrorMessage = "Năm sản xuất không hợp lệ")]
    [Display(Name = "Năm sản xuất")]
    public short? NamSanXuat { get; set; }

    [StringLength(50)]
    [Display(Name = "Màu sắc")]
    public string? MauSac { get; set; }

    [StringLength(500)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
    [Display(Name = "Trạng thái")]
    public string TrangThai { get; set; } = "Sẵn sàng";

    [Display(Name = "Ảnh xe (JPG/PNG/WEBP)")]
    public IFormFile? AnhMoi { get; set; }
    public string? HinhAnhHienTai { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Giá/ngày phải không âm")]
    [Display(Name = "Giá/ngày")]
    public decimal GiaTheoNgay { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Giá/tuần phải không âm")]
    [Display(Name = "Giá/tuần")]
    public decimal GiaTheoTuan { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Giá/tháng phải không âm")]
    [Display(Name = "Giá/tháng")]
    public decimal GiaTheoThang { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999", ErrorMessage = "Tiền cọc phải không âm")]
    [Display(Name = "Tiền cọc")]
    public decimal TienCoc { get; set; }
}
