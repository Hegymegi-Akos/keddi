using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarathonAPI.Data;
using MarathonAPI.Models;
using MarathonAPI.DTOs;

namespace MarathonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FutokController : ControllerBase
    {
        private readonly MarathonContext _context;

        public FutokController(MarathonContext context)
        {
            _context = context;
        }

        // GET: api/futok
        // 1. Visszatér a futók adataival
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Futo>>> GetFutok()
        {
            return await _context.Futok.ToListAsync();
        }

        // GET: api/futok/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Futo>> GetFuto(int id)
        {
            var futo = await _context.Futok.FindAsync(id);

            if (futo == null)
            {
                return NotFound();
            }

            return futo;
        }

        // GET: api/futok/5/eredmenyek
        // 2. Visszatér egy adott futó összes eredményével
        [HttpGet("{id}/eredmenyek")]
        public async Task<ActionResult<FutoEredmenyDto>> GetFutoEredmenyek(int id)
        {
            var futo = await _context.Futok.FindAsync(id);
            if (futo == null)
            {
                return NotFound($"Futó ID {id} nem található.");
            }

            var eredmenyek = await _context.Eredmenyek
                .Where(e => e.Futo == id)
                .OrderBy(e => e.Kor)
                .ToListAsync();

            var result = new FutoEredmenyDto
            {
                Futo = futo,
                Eredmenyek = eredmenyek
            };

            return Ok(result);
        }

        // DELETE: api/futok/5
        // 4. Képes törölni rekordot a futok táblából id alapján
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuto(int id)
        {
            var futo = await _context.Futok.FindAsync(id);
            if (futo == null)
            {
                return NotFound($"Futó ID {id} nem található.");
            }

            _context.Futok.Remove(futo);
            await _context.SaveChangesAsync();

            return Ok($"Futó ID {id} ({futo.Fnev}) törölve.");
        }

        // GET: api/futok/noi
        // 6. Listázza ki a női futók nevét és születési évét ABC sorrendben
        [HttpGet("noi")]
        public async Task<ActionResult<IEnumerable<NoiFutoDto>>> GetNoiFutok()
        {
            var noiFutok = await _context.Futok
                .Where(f => f.Ffi == 0)
                .OrderBy(f => f.Fnev)
                .Select(f => new NoiFutoDto
                {
                    Nev = f.Fnev,
                    SzuletesiEv = f.Szulev
                })
                .ToListAsync();

            return Ok(noiFutok);
        }
    }
}