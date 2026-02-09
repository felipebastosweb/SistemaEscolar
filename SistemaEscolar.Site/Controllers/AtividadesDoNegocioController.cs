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
public class AtividadesDoNegocioController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AtividadesDoNegocioController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/AtividadesDoNegocio
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AtividadeDoNegocio>>> GetAtividadeDoNegocio()
    {
        return await _context.AtividadeDoNegocio.ToListAsync();
    }

    // GET: api/AtividadesDoNegocio/5
    [HttpGet("{id}")]
    public async Task<ActionResult<AtividadeDoNegocio>> GetAtividadeDoNegocio(int id)
    {
        var atividadeDoNegocio = await _context.AtividadeDoNegocio.FindAsync(id);

        if (atividadeDoNegocio == null)
        {
            return NotFound();
        }

        return atividadeDoNegocio;
    }

    // PUT: api/AtividadesDoNegocio/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutAtividadeDoNegocio(int id, AtividadeDoNegocio atividadeDoNegocio)
    {
        if (id != atividadeDoNegocio.Id)
        {
            return BadRequest();
        }

        _context.Entry(atividadeDoNegocio).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AtividadeDoNegocioExists(id))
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

    // POST: api/AtividadesDoNegocio
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<AtividadeDoNegocio>> PostAtividadeDoNegocio(AtividadeDoNegocio atividadeDoNegocio)
    {
        _context.AtividadeDoNegocio.Add(atividadeDoNegocio);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAtividadeDoNegocio", new { id = atividadeDoNegocio.Id }, atividadeDoNegocio);
    }

    // DELETE: api/AtividadesDoNegocio/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteAtividadeDoNegocio(int id)
    {
        var atividadeDoNegocio = await _context.AtividadeDoNegocio.FindAsync(id);
        if (atividadeDoNegocio == null)
        {
            return NotFound();
        }

        _context.AtividadeDoNegocio.Remove(atividadeDoNegocio);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AtividadeDoNegocioExists(int id)
    {
        return _context.AtividadeDoNegocio.Any(e => e.Id == id);
    }
}
