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
public class TurmasController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TurmasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Turmas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Turma>>> GetTurma()
    {
        return await _context.Turma.ToListAsync();
    }

    // GET: api/Turmas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Turma>> GetTurma(int id)
    {
        var turma = await _context.Turma.FindAsync(id);

        if (turma == null)
        {
            return NotFound();
        }

        return turma;
    }

    // PUT: api/Turmas/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutTurma(int id, Turma turma)
    {
        if (id != turma.Id)
        {
            return BadRequest();
        }

        _context.Entry(turma).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TurmaExists(id))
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

    // POST: api/Turmas
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Turma>> PostTurma(Turma turma)
    {
        _context.Turma.Add(turma);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetTurma", new { id = turma.Id }, turma);
    }

    // DELETE: api/Turmas/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteTurma(int id)
    {
        var turma = await _context.Turma.FindAsync(id);
        if (turma == null)
        {
            return NotFound();
        }

        _context.Turma.Remove(turma);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TurmaExists(int id)
    {
        return _context.Turma.Any(e => e.Id == id);
    }
}
