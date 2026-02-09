namespace SistemaEscolar.Shared.Controllers;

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
public class SeriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SeriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Series
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Serie>>> GetSerie()
    {
        return await _context.Serie.ToListAsync();
    }

    // GET: api/Series/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Serie>> GetSerie(int id)
    {
        var serie = await _context.Serie.FindAsync(id);

        if (serie == null)
        {
            return NotFound();
        }

        return serie;
    }

    // PUT: api/Series/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutSerie(int id, Serie serie)
    {
        if (id != serie.Id)
        {
            return BadRequest();
        }

        _context.Entry(serie).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SerieExists(id))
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

    // POST: api/Series
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Serie>> PostSerie(Serie serie)
    {
        _context.Serie.Add(serie);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSerie", new { id = serie.Id }, serie);
    }

    // DELETE: api/Series/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteSerie(int id)
    {
        var serie = await _context.Serie.FindAsync(id);
        if (serie == null)
        {
            return NotFound();
        }

        _context.Serie.Remove(serie);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SerieExists(int id)
    {
        return _context.Serie.Any(e => e.Id == id);
    }
}
