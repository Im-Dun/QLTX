namespace QLTX.Models
{
    public enum TrangThaiHopDong
    {
        DaDat = 0,
        DangThue = 1,
        DaTra = 2,
        DaHuy = 3
    }

    public class HopDongThue
    {
        public int MaHopDong { get; set; }

        public int MaKhachHang { get; set; }

        public int MaXe { get; set; }

        public DateOnly NgayThue { get; set; }

        public DateOnly NgayTra { get; set; }

        public int SoNgay { get; set; }

        public decimal TongTien { get; set; }

        public TrangThaiHopDong TrangThai { get; set; } = TrangThaiHopDong.DaDat;
    }
}
