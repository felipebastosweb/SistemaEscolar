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
public class RegioesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RegioesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Regioes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Regiao>>> GetRegiao()
    {
        return await _context.Regiao.ToListAsync();
    }

    // GET: api/Regioes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Regiao>> GetRegiao(int id)
    {
        var regiao = await _context.Regiao.FindAsync(id);

        if (regiao == null)
        {
            return NotFound();
        }

        return regiao;
    }

    // PUT: api/Regioes/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutRegiao(int id, Regiao regiao)
    {
        if (id != regiao.Id)
        {
            return BadRequest();
        }

        _context.Entry(regiao).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RegiaoExists(id))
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

    // POST: api/Regioes
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Regiao>> PostRegiao(Regiao regiao)
    {
        _context.Regiao.Add(regiao);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetRegiao", new { id = regiao.Id }, regiao);
    }

    // DELETE: api/Regioes/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteRegiao(int id)
    {
        var regiao = await _context.Regiao.FindAsync(id);
        if (regiao == null)
        {
            return NotFound();
        }

        _context.Regiao.Remove(regiao);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RegiaoExists(int id)
    {
        return _context.Regiao.Any(e => e.Id == id);
    }
}
