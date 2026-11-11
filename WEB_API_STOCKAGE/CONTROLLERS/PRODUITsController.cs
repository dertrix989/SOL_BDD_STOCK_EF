using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BDD_STOCK_EF.MODELS;

[Route("api/[controller]")]
[ApiController]
public class PRODUITsController : ControllerBase
{
    private readonly BDD_STOCK _context;
    public PRODUITsController(BDD_STOCK context)
    {
        _context = context;
    }

    // GET: api/PRODUIT
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PRODUIT>>> GetPRODUIT()
    {
        return await _context.Les_Produits.ToListAsync();
    }

    // GET: api/PRODUIT/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PRODUIT>> GetPRODUIT(int id)
    {
        var produit = await _context.Les_Produits.FindAsync(id);

        if (produit == null)
        {
            return NotFound();
        }

        return produit;
    }

    // PUT: api/PRODUIT/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutPRODUIT(int? id, PRODUIT produit)
    {
        if (id != produit.Id)
        {
            return BadRequest();
        }

        _context.Entry(produit).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PRODUITExists(id))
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

    // POST: api/PRODUIT
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<PRODUIT>> PostPRODUIT(PRODUIT produit)
    {
        _context.Les_Produits.Add(produit);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetPRODUIT", new { id = produit.Id }, produit);
    }

    // DELETE: api/PRODUIT/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePRODUIT(int? id)
    {
        var produit = await _context.Les_Produits.FindAsync(id);
        if (produit == null)
        {
            return NotFound();
        }

        _context.Les_Produits.Remove(produit);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool PRODUITExists(int? id)
    {
        return _context.Les_Produits.Any(e => e.Id == id);
    }
}
