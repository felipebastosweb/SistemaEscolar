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
public class LinguagensController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public LinguagensController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Linguagens
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Linguagem>>> GetLinguagem()
    {
        return await _context.Linguagem.ToListAsync();
    }

    // GET: api/Linguagens/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Linguagem>> GetLinguagem(int id)
    {
        var linguagem = await _context.Linguagem.FindAsync(id);

        if (linguagem == null)
        {
            return NotFound();
        }

        return linguagem;
    }

    // PUT: api/Linguagens/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> PutLinguagem(int id, Linguagem linguagem)
    {
        if (id != linguagem.Id)
        {
            return BadRequest();
        }

        _context.Entry(linguagem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LinguagemExists(id))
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

    // POST: api/Linguagens
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Linguagem>> PostLinguagem(Linguagem linguagem)
    {
        _context.Linguagem.Add(linguagem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetLinguagem", new { id = linguagem.Id }, linguagem);
    }

    // DELETE: api/Linguagens/5
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteLinguagem(int id)
    {
        var linguagem = await _context.Linguagem.FindAsync(id);
        if (linguagem == null)
        {
            return NotFound();
        }

        _context.Linguagem.Remove(linguagem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool LinguagemExists(int id)
    {
        return _context.Linguagem.Any(e => e.Id == id);
    }
}
