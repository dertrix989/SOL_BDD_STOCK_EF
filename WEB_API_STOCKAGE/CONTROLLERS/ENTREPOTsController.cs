using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BDD_STOCK_EF.MODELS;

[Route("api/[controller]")]
[ApiController]
public class ENTREPOTsController : ControllerBase
{
    private readonly BDD_STOCK _context;
    public ENTREPOTsController(BDD_STOCK context)
    {
        _context = context;
    }

    // GET: api/ENTREPOT
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ENTREPOT>>> GetENTREPOT()
    {
        return await _context.Les_Entrepots.ToListAsync();
    }

    // GET: api/ENTREPOT/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ENTREPOT>> GetENTREPOT(int id)
    {
        var entrepot = await _context.Les_Entrepots.FindAsync(id);

        if (entrepot == null)
        {
            return NotFound();
        }

        return entrepot;
    }

    // PUT: api/ENTREPOT/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutENTREPOT(int? id, ENTREPOT entrepot)
    {
        if (id != entrepot.Id)
        {
            return BadRequest();
        }

        _context.Entry(entrepot).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ENTREPOTExists(id))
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

    // POST: api/ENTREPOT
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ENTREPOT>> PostENTREPOT(ENTREPOT entrepot)
    {
        _context.Les_Entrepots.Add(entrepot);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetENTREPOT", new { id = entrepot.Id }, entrepot);
    }

    // DELETE: api/ENTREPOT/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteENTREPOT(int? id)
    {
        var entrepot = await _context.Les_Entrepots.FindAsync(id);
        if (entrepot == null)
        {
            return NotFound();
        }

        _context.Les_Entrepots.Remove(entrepot);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ENTREPOTExists(int? id)
    {
        return _context.Les_Entrepots.Any(e => e.Id == id);
    }
}
