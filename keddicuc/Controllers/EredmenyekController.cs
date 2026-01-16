using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarathonAPI.Data;
using MarathonAPI.Models;
using MarathonAPI.DTOs;

namespace MarathonAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EredmenyekController : ControllerBase
    {
        private readonly MarathonContext _context;

        public EredmenyekController(MarathonContext context)
        {
            _context = context;
        }

        // GET: api/eredmenyek
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Eredmeny>>> GetEredmenyek()
        {
            return await _context.Eredmenyek
                .Include(e => e.FutoNavigation)
                .ToListAsync();
        }

        // PUT: api/eredmenyek/modosit
        // 3. Módosít egy adott futó eredményeit
        [HttpPut("modosit")]
        public async Task<IActionResult> ModositEredmeny([FromBody] EredmenyModositDto dto)
        {
            var eredmeny = await _context.Eredmenyek
                .FirstOrDefaultAsync(e => e.Futo == dto.Futo && e.Kor == dto.Kor);

            if (eredmeny == null)
            {
                return NotFound($"Eredmény nem található: Futó {dto.Futo}, Kör {dto.Kor}");
            }

            eredmeny.Ido = dto.UjIdo;
            await _context.SaveChangesAsync();

            return Ok($"Futó {dto.Futo}, {dto.Kor}. kör ideje módosítva: {dto.UjIdo} mp");
        }

        // POST: api/eredmenyek/toth-antal-4kor
        // 5. Tóth Antal (1044-es rajtszámmal) 4. körös eredménye rögzítése
        [HttpPost("toth-antal-4kor")]
        public async Task<ActionResult<Eredmeny>> RogzitTothAntal4Kor()
        {
            var tothAntal = await _context.Futok
                .FirstOrDefaultAsync(f => f.Fnev == "Tóth Antal");

            if (tothAntal == null)
            {
                return NotFound("Tóth Antal nem található az adatbázisban.");
            }

            var letezikMar = await _context.Eredmenyek
                .AnyAsync(e => e.Futo == tothAntal.Fid && e.Kor == 4);

            if (letezikMar)
            {
                return BadRequest("Tóth Antal 4. körös eredménye már létezik.");
            }

            var ujEredmeny = new Eredmeny
            {
                Futo = tothAntal.Fid,
                Kor = 4,
                Ido = 15765,
                PK = 0,
                FK = 0
            };

            _context.Eredmenyek.Add(ujEredmeny);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetEredmenyek),
                new { futo = ujEredmeny.Futo, kor = ujEredmeny.Kor },
                ujEredmeny
            );
        }
    }
}