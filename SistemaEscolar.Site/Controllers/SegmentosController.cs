namespace SistemaEscolar.Site.Controllers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Site.Data;


[Route("api/[controller]")]
[ApiController]
public class SegmentosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SegmentosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Segmentos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Segmento>>> GetSegmento()
    {
        return await _context.Segmento.ToListAsync();
    }

    // GET: api/Segmentos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Segmento>> GetSegmento(int id)
    {
        var segmento = await _context.Segmento.FindAsync(id);

        if (segmento == null)
        {
            return NotFound();
        }

        return segmento;
    }

    // PUT: api/Segmentos/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutSegmento(int id, Segmento segmento)
    {
        if (id != segmento.Id)
        {
            return BadRequest();
        }

        _context.Entry(segmento).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SegmentoExists(id))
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

    // POST: api/Segmentos
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Segmento>> PostSegmento(Segmento segmento)
    {
        _context.Segmento.Add(segmento);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSegmento", new { id = segmento.Id }, segmento);
    }

    // DELETE: api/Segmentos/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteSegmento(int id)
    {
        var segmento = await _context.Segmento.FindAsync(id);
        if (segmento == null)
        {
            return NotFound();
        }

        _context.Segmento.Remove(segmento);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SegmentoExists(int id)
    {
        return _context.Segmento.Any(e => e.Id == id);
    }
}
