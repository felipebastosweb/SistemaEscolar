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
public class FuncionarioDependentesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public FuncionarioDependentesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/FuncionarioDependentes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FuncionarioDependente>>> GetFuncionarioDependente()
    {
        return await _context.FuncionarioDependente.ToListAsync();
    }

    // GET: api/FuncionarioDependentes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<FuncionarioDependente>> GetFuncionarioDependente(int id)
    {
        var funcionarioDependente = await _context.FuncionarioDependente.FindAsync(id);

        if (funcionarioDependente == null)
        {
            return NotFound();
        }

        return funcionarioDependente;
    }

    // PUT: api/FuncionarioDependentes/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFuncionarioDependente(int id, FuncionarioDependente funcionarioDependente)
    {
        if (id != funcionarioDependente.Id)
        {
            return BadRequest();
        }

        _context.Entry(funcionarioDependente).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FuncionarioDependenteExists(id))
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

    // POST: api/FuncionarioDependentes
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<FuncionarioDependente>> PostFuncionarioDependente(FuncionarioDependente funcionarioDependente)
    {
        _context.FuncionarioDependente.Add(funcionarioDependente);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFuncionarioDependente", new { id = funcionarioDependente.Id }, funcionarioDependente);
    }

    // DELETE: api/FuncionarioDependentes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFuncionarioDependente(int id)
    {
        var funcionarioDependente = await _context.FuncionarioDependente.FindAsync(id);
        if (funcionarioDependente == null)
        {
            return NotFound();
        }

        _context.FuncionarioDependente.Remove(funcionarioDependente);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FuncionarioDependenteExists(int id)
    {
        return _context.FuncionarioDependente.Any(e => e.Id == id);
    }
}
