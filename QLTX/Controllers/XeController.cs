using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using QLTX.Data;
using QLTX.Models;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace QLTX.Controllers
{
    [Authorize]
    public class XeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public XeController(ApplicationDbContext context)
        {
            _context = context;
        }

        private static List<SelectListItem> GetTrangThaiXeSelectList()
        {
            return Enum.GetValues<TrangThaiXe>()
                .Select(v => new SelectListItem
                {
                    Value = v.ToString(),
                    Text = v.GetType()
                            .GetMember(v.ToString())
                            .First()
                            .GetCustomAttribute<DisplayAttribute>()?.Name ?? v.ToString()
                })
                .ToList();
        }

        // ADMIN LIST (giữ nguyên)
        public async Task<IActionResult> Index()
        {
            var data = await _context.Xes
                .OrderByDescending(x => x.MaXe)
                .ToListAsync();

            return View(data);
        }

        // CLIENT LIST (frontend)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ClientIndex()
        {
            var data = await _context.Xes
                .OrderByDescending(x => x.MaXe)
                .ToListAsync();

            return View(data);
        }

        // CLIENT/ADMIN DETAILS (tối thiểu để link "Chi tiết" hoạt động)
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var xe = await _context.Xes
                .FirstOrDefaultAsync(x => x.MaXe == id);

            if (xe == null)
            {
                TempData["Error"] = "Không tìm thấy xe";
                return RedirectToAction("ClientIndex");
            }

            // Lấy các xe liên quan (cùng loại)
            var xeLienQuan = await _context.Xes
                .Where(x => x.MaLoaiXe == xe.MaLoaiXe && x.MaXe != xe.MaXe && x.TrangThai == TrangThaiXe.SanSang)
                .Take(3)
                .ToListAsync();

            ViewBag.XeLienQuan = xeLienQuan ?? new List<Xe>();

            return View(xe);
        }

        public IActionResult Create()
        {
            ViewBag.TrangThaiXe = new SelectList(GetTrangThaiXeSelectList(), "Value", "Text");
            return View(new Xe { TrangThai = TrangThaiXe.SanSang });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Xe model)
        {
            ViewBag.TrangThaiXe = new SelectList(GetTrangThaiXeSelectList(), "Value", "Text");

            if (model.GiaThueNgay <= 0)
                ModelState.AddModelError(nameof(Xe.GiaThueNgay), "Giá thuê phải > 0");

            var bienSo = (model.BienSoXe ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(bienSo))
                ModelState.AddModelError(nameof(Xe.BienSoXe), "Biển số xe là bắt buộc");

            var exists = await _context.Xes.AnyAsync(x => x.BienSoXe == bienSo);
            if (exists)
                ModelState.AddModelError(nameof(Xe.BienSoXe), "Biển số xe không được trùng");

            if (!ModelState.IsValid)
                return View(model);

            model.BienSoXe = bienSo;

            _context.Xes.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm xe thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _context.Xes.FindAsync(id);
            if (entity == null) return NotFound();

            ViewBag.TrangThaiXe = new SelectList(GetTrangThaiXeSelectList(), "Value", "Text", entity.TrangThai.ToString());
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Xe model)
        {
            if (id != model.MaXe) return BadRequest();

            ViewBag.TrangThaiXe = new SelectList(GetTrangThaiXeSelectList(), "Value", "Text", model.TrangThai.ToString());

            if (model.GiaThueNgay <= 0)
                ModelState.AddModelError(nameof(Xe.GiaThueNgay), "Giá thuê phải > 0");

            var bienSo = (model.BienSoXe ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(bienSo))
                ModelState.AddModelError(nameof(Xe.BienSoXe), "Biển số xe là bắt buộc");

            var exists = await _context.Xes.AnyAsync(x => x.BienSoXe == bienSo && x.MaXe != model.MaXe);
            if (exists)
                ModelState.AddModelError(nameof(Xe.BienSoXe), "Biển số xe không được trùng");

            if (!ModelState.IsValid)
                return View(model);

            model.BienSoXe = bienSo;

            try
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Xes.AnyAsync(x => x.MaXe == model.MaXe))
                    return NotFound();
                throw;
            }

            TempData["Success"] = "Cập nhật xe thành công";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _context.Xes.FindAsync(id);
            if (entity == null) return NotFound();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Xe _)
        {
            var entity = await _context.Xes.FindAsync(id);
            if (entity == null) return NotFound();

            _context.Xes.Remove(entity);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa xe thành công";
            return RedirectToAction(nameof(Index));
        }
    }
}
