using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Site.Data;

namespace SistemaEscolar.Site.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnosLetivosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AnosLetivosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/AnosLetivos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnoLetivo>>> GetAnoLetivo()
        {
            return await _context.AnoLetivo.ToListAsync();
        }

        // GET: api/AnosLetivos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AnoLetivo>> GetAnoLetivo(int id)
        {
            var anoLetivo = await _context.AnoLetivo.FindAsync(id);

            if (anoLetivo == null)
            {
                return NotFound();
            }

            return anoLetivo;
        }

        // PUT: api/AnosLetivos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> PutAnoLetivo(int id, AnoLetivo anoLetivo)
        {
            if (id != anoLetivo.Id)
            {
                return BadRequest();
            }

            _context.Entry(anoLetivo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnoLetivoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/AnosLetivos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<AnoLetivo>> PostAnoLetivo(AnoLetivo anoLetivo)
        {
            _context.AnoLetivo.Add(anoLetivo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAnoLetivo", new { id = anoLetivo.Id }, anoLetivo);
        }

        // DELETE: api/AnosLetivos/5
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteAnoLetivo(int id)
        {
            var anoLetivo = await _context.AnoLetivo.FindAsync(id);
            if (anoLetivo == null)
            {
                return NotFound();
            }

            _context.AnoLetivo.Remove(anoLetivo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AnoLetivoExists(int id)
        {
            return _context.AnoLetivo.Any(e => e.Id == id);
        }
    }
}
