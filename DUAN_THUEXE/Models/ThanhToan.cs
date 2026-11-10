using System;
using System.Collections.Generic;

namespace DUAN_THUEXE.Models;

public partial class ThanhToan
{
    public string MaThanhToan { get; set; } = null!;

    public string MaDon { get; set; } = null!;

    public string LoaiGiaoDich { get; set; } = null!;

    public decimal? TienCoc { get; set; }

    public decimal SoTien { get; set; }

    public string? PhuongThuc { get; set; }

    public string? MaGiaoDichNganHang { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? GhiChu { get; set; }

    public virtual DonThueXe MaDonNavigation { get; set; } = null!;
}
