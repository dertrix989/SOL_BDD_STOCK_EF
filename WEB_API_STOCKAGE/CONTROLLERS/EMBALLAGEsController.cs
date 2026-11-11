using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BDD_STOCK_EF.MODELS;

[Route("api/[controller]")]
[ApiController]
public class EMBALLAGEsController : ControllerBase
{
    private readonly BDD_STOCK _context;
    public EMBALLAGEsController(BDD_STOCK context)
    {
        _context = context;
    }

    // GET: api/EMBALLAGE
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EMBALLAGE>>> GetEMBALLAGE()
    {
        return await _context.Les_Emballages.ToListAsync();
    }

    // GET: api/EMBALLAGE/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EMBALLAGE>> GetEMBALLAGE(int id)
    {
        var emballage = await _context.Les_Emballages.FindAsync(id);

        if (emballage == null)
        {
            return NotFound();
        }

        return emballage;
    }

    // PUT: api/EMBALLAGE/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEMBALLAGE(int? id, EMBALLAGE emballage)
    {
        if (id != emballage.Id)
        {
            return BadRequest();
        }

        _context.Entry(emballage).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EMBALLAGEExists(id))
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

    // POST: api/EMBALLAGE
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<EMBALLAGE>> PostEMBALLAGE(EMBALLAGE emballage)
    {
        _context.Les_Emballages.Add(emballage);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetEMBALLAGE", new { id = emballage.Id }, emballage);
    }

    // DELETE: api/EMBALLAGE/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEMBALLAGE(int? id)
    {
        var emballage = await _context.Les_Emballages.FindAsync(id);
        if (emballage == null)
        {
            return NotFound();
        }

        _context.Les_Emballages.Remove(emballage);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EMBALLAGEExists(int? id)
    {
        return _context.Les_Emballages.Any(e => e.Id == id);
    }
}
