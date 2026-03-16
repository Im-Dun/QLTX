using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using QLTX.Data;
using QLTX.Models;

namespace QLTX.Controllers
{
    [Authorize]
    public class NguoiDungController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NguoiDungController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.NguoiDungs
                .OrderByDescending(x => x.MaNguoiDung)
                .ToListAsync();

            return View(data);
        }

        public IActionResult Create()
        {
            ViewBag.VaiTroNguoiDung = new SelectList(Enum.GetValues<VaiTroNguoiDung>());
            return View(new NguoiDung { VaiTro = VaiTroNguoiDung.Customer });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NguoiDung model)
        {
            ViewBag.VaiTroNguoiDung = new SelectList(Enum.GetValues<VaiTroNguoiDung>());

            model.TenDangNhap = (model.TenDangNhap ?? string.Empty).Trim();
            model.HoTen = (model.HoTen ?? string.Empty).Trim();

            if (ModelState.IsValid)
            {
                var exists = await _context.NguoiDungs.AnyAsync(x => x.TenDangNhap == model.TenDangNhap);
                if (exists)
                    ModelState.AddModelError(nameof(NguoiDung.TenDangNhap), "Tên đăng nhập không được trùng");
            }

            if (!ModelState.IsValid)
                return View(model);

            // Hash mật khẩu trước khi lưu
            var hasher = new PasswordHasher<NguoiDung>();
            model.MatKhau = hasher.HashPassword(model, model.MatKhau);

            _context.NguoiDungs.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm khách hàng thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.NguoiDungs.FindAsync(id);
            if (entity == null) return NotFound();

            // Không trả hash ra UI; để trống để user nhập nếu muốn đổi
            entity.MatKhau = string.Empty;

            ViewBag.VaiTroNguoiDung = new SelectList(Enum.GetValues<VaiTroNguoiDung>(), entity.VaiTro);
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NguoiDung model)
        {
            if (id != model.MaNguoiDung) return BadRequest();

            ViewBag.VaiTroNguoiDung = new SelectList(Enum.GetValues<VaiTroNguoiDung>(), model.VaiTro);

            model.TenDangNhap = (model.TenDangNhap ?? string.Empty).Trim();
            model.HoTen = (model.HoTen ?? string.Empty).Trim();

            if (ModelState.IsValid)
            {
                var exists = await _context.NguoiDungs.AnyAsync(x =>
                    x.TenDangNhap == model.TenDangNhap && x.MaNguoiDung != model.MaNguoiDung);

                if (exists)
                    ModelState.AddModelError(nameof(NguoiDung.TenDangNhap), "Tên đăng nhập không được trùng");
            }

            if (!ModelState.IsValid)
                return View(model);

            var entity = await _context.NguoiDungs.FindAsync(id);
            if (entity == null) return NotFound();

            // Update fields
            entity.TenDangNhap = model.TenDangNhap;
            entity.HoTen = model.HoTen;
            entity.VaiTro = model.VaiTro;
            entity.SDT = model.SDT;
            entity.Email = model.Email;
            entity.CCCD = model.CCCD;
            entity.GiayPhepLaiXe = model.GiayPhepLaiXe;

            // Nếu admin để trống thì giữ nguyên mật khẩu cũ; nếu nhập thì hash lại
            var newPassword = (model.MatKhau ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(newPassword))
            {
                var hasher = new PasswordHasher<NguoiDung>();
                entity.MatKhau = hasher.HashPassword(entity, newPassword);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật khách hàng thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.NguoiDungs.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, NguoiDung _)
        {
            var entity = await _context.NguoiDungs.FindAsync(id);
            if (entity == null) return NotFound();

            _context.NguoiDungs.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa khách hàng thành công";
            return RedirectToAction(nameof(Index));
        }
    }
}
