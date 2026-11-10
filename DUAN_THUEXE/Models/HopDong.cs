using System;
using System.Collections.Generic;

namespace DUAN_THUEXE.Models;

public partial class HopDong
{
    public string MaHopDong { get; set; } = null!;

    public string MaDon { get; set; } = null!;

    public string? MaNhanVien { get; set; }

    public DateOnly NgayLap { get; set; }

    public DateOnly? NgayKi { get; set; }

    public DateTime? NgayBanGiao { get; set; }

    public string? TinhTrangGiao { get; set; }

    public string? TinhTrangTra { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual DonThueXe MaDonNavigation { get; set; } = null!;

    public virtual NhanVien? MaNhanVienNavigation { get; set; }
}
