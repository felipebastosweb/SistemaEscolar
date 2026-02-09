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
public class SalariosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SalariosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Salarios
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Salario>>> GetSalario()
    {
        return await _context.Salario.ToListAsync();
    }

    // GET: api/Salarios/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Salario>> GetSalario(int id)
    {
        var salario = await _context.Salario.FindAsync(id);

        if (salario == null)
        {
            return NotFound();
        }

        return salario;
    }

    // PUT: api/Salarios/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSalario(int id, Salario salario)
    {
        if (id != salario.Id)
        {
            return BadRequest();
        }

        _context.Entry(salario).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SalarioExists(id))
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

    // POST: api/Salarios
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Salario>> PostSalario(Salario salario)
    {
        _context.Salario.Add(salario);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSalario", new { id = salario.Id }, salario);
    }

    // DELETE: api/Salarios/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSalario(int id)
    {
        var salario = await _context.Salario.FindAsync(id);
        if (salario == null)
        {
            return NotFound();
        }

        _context.Salario.Remove(salario);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SalarioExists(int id)
    {
        return _context.Salario.Any(e => e.Id == id);
    }
}
