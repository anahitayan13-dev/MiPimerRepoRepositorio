using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApliUtn.Entidades;
using ApliUtn.Api.Data;

[Route("api/[controller]")]
[ApiController]
public class FacturasController : ControllerBase
{
    private readonly DataContext _context;
    public FacturasController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Facturas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Factura>>> GetFactura()
    {
        return await _context.Factura.ToListAsync();
    }

    // GET: api/Facturas/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Factura>> GetFactura(int id)
    {
        var factura = await _context.Factura
            .Include(f => f.Cliente)   // Incluye el Cliente relacionado
            .Include(f => f.Proveedor) // Incluye el Proveedor relacionado
            .FirstOrDefaultAsync(f => f.Id == id);

        if (factura == null)
        {
            return NotFound();
        }

        return factura;
    }

    // PUT: api/Facturas/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFactura(int id, Factura factura)
    {
        if (id != factura.Id)
        {
            return BadRequest();
        }

        _context.Entry(factura).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FacturaExists(id))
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

    // POST: api/Facturas
    [HttpPost]
    public async Task<ActionResult<Factura>> PostFactura(Factura factura)
    {
        _context.Factura.Add(factura);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFactura), new { id = factura.Id }, factura);
    }

    // DELETE: api/Facturas/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFactura(int id)
    {
        var factura = await _context.Factura.FindAsync(id);
        if (factura == null)
        {
            return NotFound();
        }

        _context.Factura.Remove(factura);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FacturaExists(int id)
    {
        return _context.Factura.Any(e => e.Id == id);
    }
}