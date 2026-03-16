using System.ComponentModel.DataAnnotations;

namespace QLTX.Models
{
    public enum TrangThaiXe
    {
        [Display(Name = "Sẵn sàng")]
        SanSang = 0,

        [Display(Name = "Đang cho thuê")]
        DangChoThue = 1,

        [Display(Name = "Bảo trì")]
        BaoTri = 2
    }

    public class Xe
    {
        public int MaXe { get; set; }

        public string BienSoXe { get; set; } = string.Empty;

        public string TenXe { get; set; } = string.Empty;

        public string Hang { get; set; } = string.Empty;

        public int MaLoaiXe { get; set; }

        public int NamSanXuat { get; set; }

        public string MauSac { get; set; } = string.Empty;

        public int SoCho { get; set; }

        public decimal GiaThueNgay { get; set; }

        public TrangThaiXe TrangThai { get; set; } = TrangThaiXe.SanSang;

        public string? HinhAnh { get; set; }
    }
}