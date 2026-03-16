namespace QLTX.Models.ViewModels
{
    public class AdminThongKeViewModel
    {
        public decimal DoanhThu { get; set; }
        public int TongHopDong { get; set; }
        public int XeDangChoThue { get; set; }
        public int SoNgayThueTrungBinh { get; set; }

        // Thống kê nâng cao
        public List<DoanhThuTheoThangViewModel> DoanhThuTheoThang { get; set; } = new();
        public List<XeThueNhieuViewModel> Top5XeThueNhieu { get; set; } = new();
        public List<Xe> DanhSachXeDangChoThue { get; set; } = new();
    }

    public class DoanhThuTheoThangViewModel
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoHopDong { get; set; }
    }

    public class XeThueNhieuViewModel
    {
        public int MaXe { get; set; }
        public string BienSoXe { get; set; } = string.Empty;
        public string TenXe { get; set; } = string.Empty;
        public string Hang { get; set; } = string.Empty;
        public int SoLanThue { get; set; }
        public decimal TongDoanhThu { get; set; }
    }
}