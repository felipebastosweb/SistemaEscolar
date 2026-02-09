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
public class EmpresaAtividadesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EmpresaAtividadesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/EmpresaAtividades
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmpresaAtividade>>> GetEmpresaAtividade()
    {
        return await _context.EmpresaAtividade.ToListAsync();
    }

    // GET: api/EmpresaAtividades/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EmpresaAtividade>> GetEmpresaAtividade(int id)
    {
        var empresaAtividade = await _context.EmpresaAtividade.FindAsync(id);

        if (empresaAtividade == null)
        {
            return NotFound();
        }

        return empresaAtividade;
    }

    // PUT: api/EmpresaAtividades/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutEmpresaAtividade(int id, EmpresaAtividade empresaAtividade)
    {
        if (id != empresaAtividade.Id)
        {
            return BadRequest();
        }

        _context.Entry(empresaAtividade).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EmpresaAtividadeExists(id))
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

    // POST: api/EmpresaAtividades
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<EmpresaAtividade>> PostEmpresaAtividade(EmpresaAtividade empresaAtividade)
    {
        _context.EmpresaAtividade.Add(empresaAtividade);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetEmpresaAtividade", new { id = empresaAtividade.Id }, empresaAtividade);
    }

    // DELETE: api/EmpresaAtividades/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteEmpresaAtividade(int id)
    {
        var empresaAtividade = await _context.EmpresaAtividade.FindAsync(id);
        if (empresaAtividade == null)
        {
            return NotFound();
        }

        _context.EmpresaAtividade.Remove(empresaAtividade);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EmpresaAtividadeExists(int id)
    {
        return _context.EmpresaAtividade.Any(e => e.Id == id);
    }
}
