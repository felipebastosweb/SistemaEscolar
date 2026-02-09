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
public class CargosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CargosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Cargos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cargo>>> GetCargo()
    {
        return await _context.Cargo.ToListAsync();
    }

    // GET: api/Cargos/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Cargo>> GetCargo(int id)
    {
        var cargo = await _context.Cargo.FindAsync(id);

        if (cargo == null)
        {
            return NotFound();
        }

        return cargo;
    }

    // PUT: api/Cargos/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCargo(int id, Cargo cargo)
    {
        if (id != cargo.Id)
        {
            return BadRequest();
        }

        _context.Entry(cargo).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CargoExists(id))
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

    // POST: api/Cargos
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Cargo>> PostCargo(Cargo cargo)
    {
        _context.Cargo.Add(cargo);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCargo", new { id = cargo.Id }, cargo);
    }

    // DELETE: api/Cargos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCargo(int id)
    {
        var cargo = await _context.Cargo.FindAsync(id);
        if (cargo == null)
        {
            return NotFound();
        }

        _context.Cargo.Remove(cargo);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CargoExists(int id)
    {
        return _context.Cargo.Any(e => e.Id == id);
    }
}
