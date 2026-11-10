using System;
using System.Collections.Generic;

namespace DUAN_THUEXE.Models;

public partial class HuyDonXe
{
    public int MaHuyDon { get; set; }

    public string MaDon { get; set; } = null!;

    public string? MaNhanVien { get; set; }

    public DateTime NgayHuy { get; set; }

    public string LyDoHuy { get; set; } = null!;

    public decimal? TienDaThanhToan { get; set; }

    public decimal? TienPhatHuy { get; set; }

    public decimal? TienHoanTra { get; set; }

    public string TrangThaiHuy { get; set; } = null!;

    public virtual DonThueXe MaDonNavigation { get; set; } = null!;

    public virtual NhanVien? MaNhanVienNavigation { get; set; }
}
