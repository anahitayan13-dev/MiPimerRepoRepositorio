using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApliUtn.Entidades;
using ApliUtn.Api.Data;

[Route("api/[controller]")]
[ApiController]
public class ProveedoresController : ControllerBase
{
    private readonly DataContext _context;
    public ProveedoresController(DataContext context)
    {
        _context = context;
    }

    // GET: api/Proveedor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Proveedor>>> GetProveedor()
    {
        return await _context.Proveedor.ToListAsync();
    }

    // GET: api/Proveedor/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Proveedor>> GetProveedor(int id)
    {
        var proveedor = await _context.Proveedor.FindAsync(id);

        if (proveedor == null)
        {
            return NotFound();
        }

        return proveedor;
    }

    // PUT: api/Proveedor/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutProveedor(int? id, Proveedor proveedor)
    {
        if (id != proveedor.Id)
        {
            return BadRequest();
        }

        _context.Entry(proveedor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProveedorExists(id))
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

    // POST: api/Proveedor
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Proveedor>> PostProveedor(Proveedor proveedor)
    {
        _context.Proveedor.Add(proveedor);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetProveedor", new { id = proveedor.Id }, proveedor);
    }

    // DELETE: api/Proveedor/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProveedor(int? id)
    {
        var proveedor = await _context.Proveedor.FindAsync(id);
        if (proveedor == null)
        {
            return NotFound();
        }

        _context.Proveedor.Remove(proveedor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ProveedorExists(int? id)
    {
        return _context.Proveedor.Any(e => e.Id == id);
    }
}
