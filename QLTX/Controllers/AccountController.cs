using QLTX.Data;
using QLTX.Models;
using QLTX.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace QLTX.Controllers
{
    // Xác thực controller
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        //đăng ký
        // AllowAnonymous là cho phép truy cập cho người dùng không xác định
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // Xử lý phương thức đăng ký
        [HttpPost]
        [AllowAnonymous]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Kiểm tra username đã tồn tại
            if (_context.NguoiDungs.Any(u => u.TenDangNhap == model.UserName))
            {
                ModelState.AddModelError("UserName", "Tài khoản đã tồn tại");
                return View(model);
            }

            var hasher = new PasswordHasher<NguoiDung>();
            var nguoiDung = new NguoiDung
            {
                TenDangNhap = model.UserName,
                HoTen = model.UserName, // giữ tạm để pass validation hiện tại
                VaiTro = VaiTroNguoiDung.Customer
            };

            // MatKhau lưu hash
            nguoiDung.MatKhau = hasher.HashPassword(nguoiDung, model.Password);

            _context.NguoiDungs.Add(nguoiDung);
            _context.SaveChanges();

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        //đăng nhập
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous] // Cho phép truy cập khi chưa đăng nhập
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Validate dữ liệu form
            if (!ModelState.IsValid)
                return View(model);

            // Tìm người dùng theo username
            var nguoiDung = _context.NguoiDungs
                .FirstOrDefault(u => u.TenDangNhap == model.UserName);

            if (nguoiDung == null)
            {
                ModelState.AddModelError("", "Sai tài khoản");
                return View(model);
            }

            // So sánh mật khẩu (hash) - dùng MatKhau như PasswordHash
            var hasher = new PasswordHasher<NguoiDung>();
            var result = hasher.VerifyHashedPassword(
                nguoiDung, nguoiDung.MatKhau, model.Password);

            if (result != PasswordVerificationResult.Success)
            {
                ModelState.AddModelError("", "Sai mật khẩu");
                return View(model);
            }

            // Map role -> string để claim (match [Authorize(Roles="Admin")])
            var roleString = nguoiDung.VaiTro == VaiTroNguoiDung.Admin ? "Admin" : "Customer";

            // Tạo claims để lưu vào cookie xác thực
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, nguoiDung.TenDangNhap),
                new Claim(ClaimTypes.Role, roleString)
            };

            // Scheme phải trùng với cấu hình Authentication
            var identity = new ClaimsIdentity(claims, "MyCookie2");
            var principal = new ClaimsPrincipal(identity);

            // Đăng nhập: ghi cookie
            await HttpContext.SignInAsync("MyCookie2", principal);

            // Điều hướng theo role
            if (roleString == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Index", "Home");
        }

        // Đăng xuất
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookie2");
            return RedirectToAction("Index", "Home");
        }
    }
}