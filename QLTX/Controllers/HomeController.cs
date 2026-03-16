using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLTX.Data;
using QLTX.Models;

namespace QLTX.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Lấy 6 xe nổi bật (xe có giá cao, trạng thái sẵn sàng)
            var xeNoiBat = await _context.Xes
                .Where(x => x.TrangThai == TrangThaiXe.SanSang)
                .OrderByDescending(x => x.GiaThueNgay)
                .Take(6)
                .ToListAsync();

            ViewBag.XeNoiBat = xeNoiBat;

            // Lấy danh sách loại xe cho dropdown
            ViewBag.LoaiXes = new SelectList(
                await _context.LoaiXes.ToListAsync(),
                "MaLoaiXe", "TenLoai");

            return View();
        }

        // Trang tìm xe trống
        public async Task<IActionResult> TimXe(DateOnly? ngayThue, DateOnly? ngayTra, int? maLoaiXe)
        {
            ViewBag.LoaiXes = new SelectList(
                await _context.LoaiXes.ToListAsync(),
                "MaLoaiXe", "TenLoai", maLoaiXe);

            var today = DateOnly.FromDateTime(DateTime.Now);

            // Validation
            if (ngayThue.HasValue && ngayThue.Value < today)
            {
                TempData["Error"] = "Ngày thuê phải >= hôm nay";
                ngayThue = today;
            }

            if (ngayTra.HasValue && ngayThue.HasValue && ngayTra.Value <= ngayThue.Value)
            {
                TempData["Error"] = "Ngày trả phải sau ngày thuê";
                ngayTra = ngayThue.Value.AddDays(1);
            }

            ViewBag.NgayThue = ngayThue ?? today;
            ViewBag.NgayTra = ngayTra ?? today.AddDays(1);

            // Nếu chưa chọn ngày thì chỉ hiển thị form
            if (!ngayThue.HasValue || !ngayTra.HasValue)
            {
                ViewBag.DanhSachXe = new List<Xe>();
                return View();
            }

            // Tìm xe trống: xe KHÔNG có hợp đồng nào trong khoảng [ngayThue, ngayTra] với trạng thái Đã đặt/Đang thuê
            var xeDaDat = await _context.HopDongThues
                .Where(hd =>
                    (hd.TrangThai == TrangThaiHopDong.DaDat || hd.TrangThai == TrangThaiHopDong.DangThue) &&
                    ((ngayThue.Value >= hd.NgayThue && ngayThue.Value < hd.NgayTra) ||
                     (ngayTra.Value > hd.NgayThue && ngayTra.Value <= hd.NgayTra) ||
                     (ngayThue.Value <= hd.NgayThue && ngayTra.Value >= hd.NgayTra)))
                .Select(hd => hd.MaXe)
                .Distinct()
                .ToListAsync();

            var query = _context.Xes
                .Where(x => x.TrangThai == TrangThaiXe.SanSang && !xeDaDat.Contains(x.MaXe));

            // Lọc theo loại xe nếu có
            if (maLoaiXe.HasValue && maLoaiXe.Value > 0)
            {
                query = query.Where(x => x.MaLoaiXe == maLoaiXe.Value);
            }

            var danhSachXe = await query.ToListAsync();
            ViewBag.DanhSachXe = danhSachXe;

            return View();
        }

        // Trang lịch sử thuê xe (Customer)
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> LichSuThue()
        {
            // Lấy thông tin người dùng hiện tại
            var username = User.Identity?.Name;

            // Debug: Log username
            _logger.LogInformation($"LichSuThue: Username = {username}");

            if (string.IsNullOrEmpty(username))
            {
                TempData["Error"] = "Bạn chưa đăng nhập";
                return RedirectToAction("Login", "Account");
            }

            var nguoiDung = await _context.NguoiDungs
                .FirstOrDefaultAsync(x => x.TenDangNhap == username);

            // Debug: Log người dùng
            if (nguoiDung == null)
            {
                _logger.LogWarning($"LichSuThue: Không tìm thấy NguoiDung với TenDangNhap = {username}");
                TempData["Error"] = "Không tìm thấy thông tin người dùng";
                return RedirectToAction(nameof(Index));
            }

            _logger.LogInformation($"LichSuThue: MaNguoiDung = {nguoiDung.MaNguoiDung}");

            var hopDongs = await _context.HopDongThues
                .Where(x => x.MaKhachHang == nguoiDung.MaNguoiDung)
                .OrderByDescending(x => x.MaHopDong)
                .ToListAsync();

            // Debug: Log số lượng hợp đồng
            _logger.LogInformation($"LichSuThue: Số hợp đồng = {hopDongs.Count}");

            // Lấy thông tin xe cho mỗi hợp đồng
            var danhSachXe = await _context.Xes.ToListAsync();
            ViewBag.DanhSachXe = danhSachXe;

            return View(hopDongs);
        }

        // Hủy đặt thuê (trước 1 ngày)
        [Authorize(Roles = "Customer,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDatThue(int id)
        {
            var username = User.Identity?.Name;
            var nguoiDung = await _context.NguoiDungs
                .FirstOrDefaultAsync(x => x.TenDangNhap == username);

            if (nguoiDung == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin người dùng";
                return RedirectToAction(nameof(LichSuThue));
            }

            var hopDong = await _context.HopDongThues.FindAsync(id);
            if (hopDong == null || hopDong.MaKhachHang != nguoiDung.MaNguoiDung)
            {
                TempData["Error"] = "Không tìm thấy hợp đồng";
                return RedirectToAction(nameof(LichSuThue));
            }

            // Kiểm tra: Chỉ hủy nếu Ngày thuê - Hôm nay >= 1
            var today = DateOnly.FromDateTime(DateTime.Now);
            var soNgayConLai = hopDong.NgayThue.DayNumber - today.DayNumber;

            if (soNgayConLai < 1)
            {
                TempData["Error"] = "Chỉ có thể hủy đặt thuê trước ít nhất 1 ngày";
                return RedirectToAction(nameof(LichSuThue));
            }

            if (hopDong.TrangThai != TrangThaiHopDong.DaDat)
            {
                TempData["Error"] = "Chỉ có thể hủy hợp đồng đang ở trạng thái 'Đã đặt'.";
                return RedirectToAction(nameof(LichSuThue));
            }

            // Cập nhật trạng thái
            hopDong.TrangThai = TrangThaiHopDong.DaHuy;

            // Cập nhật trạng thái xe về sẵn sàng
            var xe = await _context.Xes.FindAsync(hopDong.MaXe);
            if (xe != null && xe.TrangThai == TrangThaiXe.DangChoThue)
            {
                xe.TrangThai = TrangThaiXe.SanSang;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hủy đặt thuê thành công";
            return RedirectToAction(nameof(LichSuThue));
        }

        // Trang đặt thuê xe
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> DatThueXe(int maXe, DateOnly? ngayThue, DateOnly? ngayTra)
        {
            var xe = await _context.Xes.FindAsync(maXe);
            if (xe == null)
            {
                TempData["Error"] = "Không tìm thấy xe";
                return RedirectToAction(nameof(Index));
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            ViewBag.Xe = xe;
            ViewBag.NgayThue = ngayThue ?? today;
            ViewBag.NgayTra = ngayTra ?? today.AddDays(1);

            // Tính số ngày và tổng tiền
            var soNgay = (ngayTra ?? today.AddDays(1)).DayNumber - (ngayThue ?? today).DayNumber;
            ViewBag.SoNgay = soNgay;
            ViewBag.TongTien = soNgay * xe.GiaThueNgay;

            return View();
        }

        [Authorize(Roles = "Customer,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatThueXe(int maXe, DateOnly ngayThue, DateOnly ngayTra)
        {
            var username = User.Identity?.Name;
            var nguoiDung = await _context.NguoiDungs
                .FirstOrDefaultAsync(x => x.TenDangNhap == username);

            if (nguoiDung == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin người dùng";
                return RedirectToAction(nameof(Index));
            }

            var xe = await _context.Xes.FindAsync(maXe);
            if (xe == null)
            {
                TempData["Error"] = "Không tìm thấy xe";
                return RedirectToAction(nameof(Index));
            }

            var today = DateOnly.FromDateTime(DateTime.Now);

            // Validation
            if (ngayThue < today)
            {
                TempData["Error"] = "Ngày thuê phải >= hôm nay";
                return RedirectToAction(nameof(DatThueXe), new { maXe, ngayThue, ngayTra });
            }

            if (ngayTra <= ngayThue)
            {
                TempData["Error"] = "Ngày trả phải sau ngày thuê";
                return RedirectToAction(nameof(DatThueXe), new { maXe, ngayThue, ngayTra });
            }

            // Kiểm tra xe có trống không
            var xeTrung = await _context.HopDongThues
                .AnyAsync(x => x.MaXe == maXe &&
                               (x.TrangThai == TrangThaiHopDong.DaDat || x.TrangThai == TrangThaiHopDong.DangThue) &&
                               ((ngayThue >= x.NgayThue && ngayThue < x.NgayTra) ||
                                (ngayTra > x.NgayThue && ngayTra <= x.NgayTra) ||
                                (ngayThue <= x.NgayThue && ngayTra >= x.NgayTra)));

            if (xeTrung)
            {
                TempData["Error"] = "Xe đã được đặt trong khoảng thời gian này";
                return RedirectToAction(nameof(TimXe), new { ngayThue, ngayTra });
            }

            // Tạo hợp đồng
            var soNgay = ngayTra.DayNumber - ngayThue.DayNumber;
            var hopDong = new HopDongThue
            {
                MaKhachHang = nguoiDung.MaNguoiDung,
                MaXe = maXe,
                NgayThue = ngayThue,
                NgayTra = ngayTra,
                SoNgay = soNgay,
                TongTien = soNgay * xe.GiaThueNgay,
                TrangThai = TrangThaiHopDong.DaDat
            };

            _context.HopDongThues.Add(hopDong);

            // Cập nhật trạng thái xe
            xe.TrangThai = TrangThaiXe.DangChoThue;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đặt thuê xe thành công! Vui lòng đến điểm nhận xe đúng hẹn.";
            return RedirectToAction(nameof(LichSuThue));
        }

        public IActionResult LienHe()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
