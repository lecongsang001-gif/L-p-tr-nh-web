namespace DUAN_THUEXE.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TongXe { get; set; }

        public int XeSanSang { get; set; }

        public int XeDangThue { get; set; }

        public int TongKhachHang { get; set; }

        public int TongDonThue { get; set; }

        public int DonChoXacNhan { get; set; }

        public int TongHopDong { get; set; }

        public List<DonThueGanDayViewModel> DonGanDay { get; set; }
            = new();
    }

    public class DonThueGanDayViewModel
    {
        public string MaDon { get; set; } = "";

        public string MaKhachHang { get; set; } = "";

        public DateTime NgayDat { get; set; }

        public string TrangThai { get; set; } = "";
    }
}