using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLTX.Data;
using QLTX.Models;

namespace QLTX.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LoaiXeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoaiXeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _context.LoaiXes
                .OrderByDescending(x => x.MaLoaiXe)
                .ToListAsync();

            return View(data);
        }

        public IActionResult Create()
        {
            return View(new LoaiXe());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoaiXe model)
        {
            model.TenLoai = (model.TenLoai ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(model.TenLoai))
                ModelState.AddModelError(nameof(LoaiXe.TenLoai), "Tên loại xe là bắt buộc");

            if (ModelState.IsValid)
            {
                var exists = await _context.LoaiXes.AnyAsync(x => x.TenLoai == model.TenLoai);
                if (exists)
                    ModelState.AddModelError(nameof(LoaiXe.TenLoai), "Tên loại xe không được trùng");
            }

            if (!ModelState.IsValid)
                return View(model);

            _context.LoaiXes.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm loại xe thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.LoaiXes.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LoaiXe model)
        {
            if (id != model.MaLoaiXe) return BadRequest();

            model.TenLoai = (model.TenLoai ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(model.TenLoai))
                ModelState.AddModelError(nameof(LoaiXe.TenLoai), "Tên loại xe là bắt buộc");

            if (ModelState.IsValid)
            {
                var exists = await _context.LoaiXes.AnyAsync(x => 
                    x.TenLoai == model.TenLoai && x.MaLoaiXe != model.MaLoaiXe);
                if (exists)
                    ModelState.AddModelError(nameof(LoaiXe.TenLoai), "Tên loại xe không được trùng");
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.LoaiXes.AnyAsync(x => x.MaLoaiXe == model.MaLoaiXe))
                    return NotFound();
                throw;
            }

            TempData["Success"] = "Cập nhật loại xe thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.LoaiXes.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entity = await _context.LoaiXes.FindAsync(id);
            if (entity == null) return NotFound();

            // Kiểm tra nếu loại xe đang được sử dụng
            var hasXe = await _context.Xes.AnyAsync(x => x.MaLoaiXe == id);
            if (hasXe)
            {
                TempData["Error"] = "Không thể xóa loại xe đang được sử dụng";
                return RedirectToAction(nameof(Index));
            }

            _context.LoaiXes.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa loại xe thành công";
            return RedirectToAction(nameof(Index));
        }
    }
}