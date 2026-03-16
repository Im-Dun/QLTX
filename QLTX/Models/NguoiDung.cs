using System.ComponentModel.DataAnnotations;

namespace QLTX.Models
{
    public enum VaiTroNguoiDung
    {
        Admin = 0,
        Customer = 1
    }

    public class NguoiDung
    {
        public int MaNguoiDung { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự")]
        public string TenDangNhap { get; set; } = string.Empty;

        // Dùng hash giống như User.PasswordHash trước đây (để đăng nhập/đăng ký hoạt động đúng)
        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(200, ErrorMessage = "Mật khẩu tối đa 200 ký tự")]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "SĐT tối đa 20 ký tự")]
        public string? SDT { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email tối đa 100 ký tự")]
        public string? Email { get; set; }

        [StringLength(20, ErrorMessage = "CCCD tối đa 20 ký tự")]
        public string? CCCD { get; set; }

        [StringLength(50, ErrorMessage = "Giấy phép lái xe tối đa 50 ký tự")]
        public string? GiayPhepLaiXe { get; set; }

        public VaiTroNguoiDung VaiTro { get; set; } = VaiTroNguoiDung.Customer;
    }
}
