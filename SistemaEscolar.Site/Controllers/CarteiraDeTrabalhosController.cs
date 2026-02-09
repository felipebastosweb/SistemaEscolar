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
public class CarteiraDeTrabalhosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CarteiraDeTrabalhosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/CarteiraDeTrabalhos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarteiraDeTrabalho>>> GetCarteiraDeTrabalho()
    {
        return await _context.CarteiraDeTrabalho.ToListAsync();
    }

    // GET: api/CarteiraDeTrabalhos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CarteiraDeTrabalho>> GetCarteiraDeTrabalho(int id)
    {
        var carteiraDeTrabalho = await _context.CarteiraDeTrabalho.FindAsync(id);

        if (carteiraDeTrabalho == null)
        {
            return NotFound();
        }

        return carteiraDeTrabalho;
    }

    // PUT: api/CarteiraDeTrabalhos/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCarteiraDeTrabalho(int id, CarteiraDeTrabalho carteiraDeTrabalho)
    {
        if (id != carteiraDeTrabalho.Id)
        {
            return BadRequest();
        }

        _context.Entry(carteiraDeTrabalho).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CarteiraDeTrabalhoExists(id))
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

    // POST: api/CarteiraDeTrabalhos
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<CarteiraDeTrabalho>> PostCarteiraDeTrabalho(CarteiraDeTrabalho carteiraDeTrabalho)
    {
        _context.CarteiraDeTrabalho.Add(carteiraDeTrabalho);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCarteiraDeTrabalho", new { id = carteiraDeTrabalho.Id }, carteiraDeTrabalho);
    }

    // DELETE: api/CarteiraDeTrabalhos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCarteiraDeTrabalho(int id)
    {
        var carteiraDeTrabalho = await _context.CarteiraDeTrabalho.FindAsync(id);
        if (carteiraDeTrabalho == null)
        {
            return NotFound();
        }

        _context.CarteiraDeTrabalho.Remove(carteiraDeTrabalho);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CarteiraDeTrabalhoExists(int id)
    {
        return _context.CarteiraDeTrabalho.Any(e => e.Id == id);
    }
}
