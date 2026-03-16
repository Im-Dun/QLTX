using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLTX.Data;
using QLTX.Models;
using QLTX.Models.ViewModels;

namespace QLTX.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewData["XeCount"] = await _context.Xes.CountAsync();
            ViewData["LoaiXeCount"] = await _context.LoaiXes.CountAsync();
            ViewData["KhachHangCount"] = await _context.NguoiDungs
                .CountAsync(x => x.VaiTro == VaiTroNguoiDung.Customer);
            ViewData["HopDongCount"] = await _context.HopDongThues.CountAsync();

            return View("~/Views/Admin/Dashboard/Index.cshtml");
        }

        public async Task<IActionResult> ThongKe()
        {
            ViewData["Title"] = "Thống kê";

            var tongHopDong = await _context.HopDongThues.CountAsync();
            var doanhThu = await _context.HopDongThues
                .Where(x => x.TrangThai == TrangThaiHopDong.DaTra)
                .SumAsync(x => (decimal?)x.TongTien) ?? 0m;

            var xeDangChoThue = await _context.Xes
                .CountAsync(x => x.TrangThai == TrangThaiXe.DangChoThue);

            var soNgayThueTrungBinh = 0;
            if (tongHopDong > 0)
            {
                var avg = await _context.HopDongThues.AverageAsync(x => (double)x.SoNgay);
                soNgayThueTrungBinh = (int)Math.Round(avg);
            }

            // Doanh thu theo tháng (12 tháng gần nhất)
            var doanhThuTheoThang = await _context.HopDongThues
                .Where(x => x.TrangThai == TrangThaiHopDong.DaTra)
                .GroupBy(x => new { x.NgayThue.Year, x.NgayThue.Month })
                .Select(g => new DoanhThuTheoThangViewModel
                {
                    Nam = g.Key.Year,
                    Thang = g.Key.Month,
                    DoanhThu = g.Sum(x => x.TongTien),
                    SoHopDong = g.Count()
                })
                .OrderByDescending(x => x.Nam)
                .ThenByDescending(x => x.Thang)
                .Take(12)
                .ToListAsync();

            // Top 5 xe được thuê nhiều nhất
            var top5XeThueNhieu = await _context.HopDongThues
                .GroupBy(x => x.MaXe)
                .Select(g => new
                {
                    MaXe = g.Key,
                    SoLanThue = g.Count(),
                    TongDoanhThu = g.Sum(x => x.TongTien)
                })
                .OrderByDescending(x => x.SoLanThue)
                .Take(5)
                .ToListAsync();

            var top5 = new List<XeThueNhieuViewModel>();
            foreach (var item in top5XeThueNhieu)
            {
                var xe = await _context.Xes.FindAsync(item.MaXe);
                if (xe != null)
                {
                    top5.Add(new XeThueNhieuViewModel
                    {
                        MaXe = xe.MaXe,
                        BienSoXe = xe.BienSoXe,
                        TenXe = xe.TenXe,
                        Hang = xe.Hang,
                        SoLanThue = item.SoLanThue,
                        TongDoanhThu = item.TongDoanhThu
                    });
                }
            }

            // Danh sách xe đang cho thuê
            var xeDangThue = await _context.Xes
                .Where(x => x.TrangThai == TrangThaiXe.DangChoThue)
                .ToListAsync();

            var vm = new AdminThongKeViewModel
            {
                DoanhThu = doanhThu,
                TongHopDong = tongHopDong,
                XeDangChoThue = xeDangChoThue,
                SoNgayThueTrungBinh = soNgayThueTrungBinh,
                DoanhThuTheoThang = doanhThuTheoThang,
                Top5XeThueNhieu = top5,
                DanhSachXeDangChoThue = xeDangThue
            };

            return View(vm);
        }
    }
}
