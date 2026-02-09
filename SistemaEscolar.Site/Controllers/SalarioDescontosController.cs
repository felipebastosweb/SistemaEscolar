namespace SistemaEscolar.Shared.Controllers;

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
public class SalarioDescontosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SalarioDescontosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/SalarioDescontos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SalarioDesconto>>> GetSalarioDesconto()
    {
        return await _context.SalarioDesconto.ToListAsync();
    }

    // GET: api/SalarioDescontos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<SalarioDesconto>> GetSalarioDesconto(int id)
    {
        var salarioDesconto = await _context.SalarioDesconto.FindAsync(id);

        if (salarioDesconto == null)
        {
            return NotFound();
        }

        return salarioDesconto;
    }

    // PUT: api/SalarioDescontos/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSalarioDesconto(int id, SalarioDesconto salarioDesconto)
    {
        if (id != salarioDesconto.Id)
        {
            return BadRequest();
        }

        _context.Entry(salarioDesconto).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SalarioDescontoExists(id))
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

    // POST: api/SalarioDescontos
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<SalarioDesconto>> PostSalarioDesconto(SalarioDesconto salarioDesconto)
    {
        _context.SalarioDesconto.Add(salarioDesconto);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSalarioDesconto", new { id = salarioDesconto.Id }, salarioDesconto);
    }

    // DELETE: api/SalarioDescontos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalarioDesconto(int id)
    {
        var salarioDesconto = await _context.SalarioDesconto.FindAsync(id);
        if (salarioDesconto == null)
        {
            return NotFound();
        }

        _context.SalarioDesconto.Remove(salarioDesconto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SalarioDescontoExists(int id)
    {
        return _context.SalarioDesconto.Any(e => e.Id == id);
    }
}
