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
    [ApiController]
    [Route("api/nguoidung")]
    public class NguoiDungApiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NguoiDungApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/NguoiDung
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.NguoiDungs.ToListAsync();
            return Ok(data);
        }

        // GET: api/NguoiDung/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sv = await _context.NguoiDungs.FindAsync(id);
            if (sv == null) return NotFound();
            return Ok(sv);
        }

        // POST: api/NguoiDung
        [HttpPost]
        public async Task<IActionResult> Create(NguoiDung NguoiDung)
        {
            _context.NguoiDungs.Add(NguoiDung);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = NguoiDung.MaNguoiDung }, NguoiDung);
        }

        // PUT: api/NguoiDung/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, NguoiDung NguoiDung)
        {
            if (id != NguoiDung.MaNguoiDung) return BadRequest();

            _context.Entry(NguoiDung).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/NguoiDung/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var mnd = await _context.NguoiDungs.FindAsync(id);
            if (mnd == null) return NotFound();

            _context.NguoiDungs.Remove(mnd);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
