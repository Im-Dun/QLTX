using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLTX.Data;
using QLTX.Models;

namespace QLTX.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HopDongThueController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HopDongThueController(ApplicationDbContext context)
        {
            _context = context;
        }

        private static List<SelectListItem> GetTrangThaiHopDongSelectList()
        {
            return Enum.GetValues<TrangThaiHopDong>()
                .Select(v => new SelectListItem
                {
                    Value = ((int)v).ToString(),
                    Text = v.ToString()
                })
                .ToList();
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.HopDongThues
                .OrderByDescending(x => x.MaHopDong)
                .ToListAsync();

            return View(data);
        }

        public async Task<IActionResult> Details(int id)
        {
            var hopDong = await _context.HopDongThues.FindAsync(id);
            if (hopDong == null) return NotFound();

            ViewBag.KhachHang = await _context.NguoiDungs
                .Where(x => x.MaNguoiDung == hopDong.MaKhachHang)
                .FirstOrDefaultAsync();

            ViewBag.Xe = await _context.Xes
                .Where(x => x.MaXe == hopDong.MaXe)
                .FirstOrDefaultAsync();

            return View(hopDong);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.KhachHangs = new SelectList(
                await _context.NguoiDungs
                    .Where(x => x.VaiTro == VaiTroNguoiDung.Customer)
                    .ToListAsync(),
                "MaNguoiDung", "HoTen");

            ViewBag.Xes = new SelectList(
                await _context.Xes
                    .Where(x => x.TrangThai == TrangThaiXe.SanSang)
                    .ToListAsync(),
                "MaXe", "TenXe");

            ViewBag.TrangThaiHopDong = new SelectList(GetTrangThaiHopDongSelectList(), "Value", "Text");

            return View(new HopDongThue 
            { 
                NgayThue = DateOnly.FromDateTime(DateTime.Now),
                NgayTra = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                TrangThai = TrangThaiHopDong.DaDat
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HopDongThue model)
        {
            ViewBag.KhachHangs = new SelectList(
                await _context.NguoiDungs
                    .Where(x => x.VaiTro == VaiTroNguoiDung.Customer)
                    .ToListAsync(),
                "MaNguoiDung", "HoTen", model.MaKhachHang);

            ViewBag.Xes = new SelectList(
                await _context.Xes
                    .Where(x => x.TrangThai == TrangThaiXe.SanSang)
                    .ToListAsync(),
                "MaXe", "TenXe", model.MaXe);

            ViewBag.TrangThaiHopDong = new SelectList(GetTrangThaiHopDongSelectList(), "Value", "Text", (int)model.TrangThai);

            // Validation: Ngày thuê >= Hôm nay
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (model.NgayThue < today)
            {
                ModelState.AddModelError(nameof(HopDongThue.NgayThue), "Ngày thuê phải >= hôm nay");
            }

            // Validation: Ngày trả > Ngày thuê
            if (model.NgayTra <= model.NgayThue)
            {
                ModelState.AddModelError(nameof(HopDongThue.NgayTra), "Ngày trả phải sau ngày thuê");
            }

            var xe = await _context.Xes.FindAsync(model.MaXe);
            if (xe == null)
            {
                ModelState.AddModelError(nameof(HopDongThue.MaXe), "Xe không tồn tại");
            }
            else
            {
                // Validation: Không cho thuê xe trùng ngày
                var xeTrungNgay = await _context.HopDongThues
                    .AnyAsync(x => x.MaXe == model.MaXe &&
                                   (x.TrangThai == TrangThaiHopDong.DaDat || x.TrangThai == TrangThaiHopDong.DangThue) &&
                                   ((model.NgayThue >= x.NgayThue && model.NgayThue < x.NgayTra) ||
                                    (model.NgayTra > x.NgayThue && model.NgayTra <= x.NgayTra) ||
                                    (model.NgayThue <= x.NgayThue && model.NgayTra >= x.NgayTra)));

                if (xeTrungNgay)
                {
                    ModelState.AddModelError(nameof(HopDongThue.MaXe), 
                        $"Xe đã được đặt trong khoảng thời gian từ {model.NgayThue:dd/MM/yyyy} đến {model.NgayTra:dd/MM/yyyy}");
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            // Tính số ngày và tổng tiền
            model.SoNgay = model.NgayTra.DayNumber - model.NgayThue.DayNumber;
            model.TongTien = model.SoNgay * xe!.GiaThueNgay;

            _context.HopDongThues.Add(model);

            // Cập nhật trạng thái xe
            if (model.TrangThai == TrangThaiHopDong.DangThue)
            {
                xe.TrangThai = TrangThaiXe.DangChoThue;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm hợp đồng thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.HopDongThues.FindAsync(id);
            if (entity == null) return NotFound();

            ViewBag.KhachHangs = new SelectList(
                await _context.NguoiDungs
                    .Where(x => x.VaiTro == VaiTroNguoiDung.Customer)
                    .ToListAsync(),
                "MaNguoiDung", "HoTen", entity.MaKhachHang);

            ViewBag.Xes = new SelectList(
                await _context.Xes.ToListAsync(),
                "MaXe", "TenXe", entity.MaXe);

            ViewBag.TrangThaiHopDong = new SelectList(GetTrangThaiHopDongSelectList(), "Value", "Text", (int)entity.TrangThai);

            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HopDongThue model)
        {
            if (id != model.MaHopDong) return BadRequest();

            ViewBag.KhachHangs = new SelectList(
                await _context.NguoiDungs
                    .Where(x => x.VaiTro == VaiTroNguoiDung.Customer)
                    .ToListAsync(),
                "MaNguoiDung", "HoTen", model.MaKhachHang);

            ViewBag.Xes = new SelectList(
                await _context.Xes.ToListAsync(),
                "MaXe", "TenXe", model.MaXe);

            ViewBag.TrangThaiHopDong = new SelectList(GetTrangThaiHopDongSelectList(), "Value", "Text", (int)model.TrangThai);

            if (model.NgayTra <= model.NgayThue)
            {
                ModelState.AddModelError(nameof(HopDongThue.NgayTra), "Ngày trả phải sau ngày thuê");
            }

            var xe = await _context.Xes.FindAsync(model.MaXe);
            if (xe == null)
            {
                ModelState.AddModelError(nameof(HopDongThue.MaXe), "Xe không tồn tại");
            }

            if (!ModelState.IsValid)
                return View(model);

            var oldEntity = await _context.HopDongThues.AsNoTracking().FirstOrDefaultAsync(x => x.MaHopDong == id);
            
            // Tính lại số ngày và tổng tiền
            model.SoNgay = model.NgayTra.DayNumber - model.NgayThue.DayNumber;
            model.TongTien = model.SoNgay * xe!.GiaThueNgay;

            // Cập nhật trạng thái xe
            if (oldEntity != null && oldEntity.TrangThai != model.TrangThai)
            {
                if (model.TrangThai == TrangThaiHopDong.DangThue)
                {
                    xe.TrangThai = TrangThaiXe.DangChoThue;
                }
                else if (model.TrangThai == TrangThaiHopDong.DaTra || model.TrangThai == TrangThaiHopDong.DaHuy)
                {
                    xe.TrangThai = TrangThaiXe.SanSang;
                }
            }

            _context.Update(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật hợp đồng thành công";
            return RedirectToAction(nameof(Index));
        }

        // Xác nhận trả xe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraXe(int id)
        {
            var hopDong = await _context.HopDongThues.FindAsync(id);
            if (hopDong == null) return NotFound();

            if (hopDong.TrangThai != TrangThaiHopDong.DangThue)
            {
                TempData["Error"] = "Chỉ có thể trả xe cho hợp đồng đang thuê";
                return RedirectToAction(nameof(Index));
            }

            // Cập nhật trạng thái hợp đồng
            hopDong.TrangThai = TrangThaiHopDong.DaTra;

            // Cập nhật trạng thái xe
            var xe = await _context.Xes.FindAsync(hopDong.MaXe);
            if (xe != null)
            {
                xe.TrangThai = TrangThaiXe.SanSang;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Xác nhận trả xe thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.HopDongThues.FindAsync(id);
            if (entity == null) return NotFound();

            ViewBag.KhachHang = await _context.NguoiDungs
                .Where(x => x.MaNguoiDung == entity.MaKhachHang)
                .FirstOrDefaultAsync();

            ViewBag.Xe = await _context.Xes
                .Where(x => x.MaXe == entity.MaXe)
                .FirstOrDefaultAsync();

            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.HopDongThues.FindAsync(id);
            if (entity == null) return NotFound();

            // Cập nhật trạng thái xe về sẵn sàng
            var xe = await _context.Xes.FindAsync(entity.MaXe);
            if (xe != null && xe.TrangThai == TrangThaiXe.DangChoThue)
            {
                xe.TrangThai = TrangThaiXe.SanSang;
            }

            _context.HopDongThues.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa hợp đồng thành công";
            return RedirectToAction(nameof(Index));
        }
    }
}