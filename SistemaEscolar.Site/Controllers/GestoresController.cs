namespace SistemaEscolar.Site.Controllers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Site.Data;


[Route("api/[controller]")]
[ApiController]
public class GestoresController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GestoresController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Gestores
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Gestor>>> GetGestor()
    {
        return await _context.Gestor.ToListAsync();
    }

    // GET: api/Gestores/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Gestor>> GetGestor(int id)
    {
        var gestor = await _context.Gestor.FindAsync(id);

        if (gestor == null)
        {
            return NotFound();
        }

        return gestor;
    }

    // PUT: api/Gestores/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGestor(int id, Gestor gestor)
    {
        if (id != gestor.Id)
        {
            return BadRequest();
        }

        _context.Entry(gestor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GestorExists(id))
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

    // POST: api/Gestores
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Gestor>> PostGestor(Gestor gestor)
    {
        _context.Gestor.Add(gestor);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetGestor", new { id = gestor.Id }, gestor);
    }

    // DELETE: api/Gestores/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGestor(int id)
    {
        var gestor = await _context.Gestor.FindAsync(id);
        if (gestor == null)
        {
            return NotFound();
        }

        _context.Gestor.Remove(gestor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GestorExists(int id)
    {
        return _context.Gestor.Any(e => e.Id == id);
    }
}
