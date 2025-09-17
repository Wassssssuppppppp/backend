using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BkiController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public BkiController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/bki
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bki>>> GetBkis()
        {
            return await _context.Bkis
                .Include(b => b.BkiStatus)
                .ToListAsync();
        }

        // GET: api/bki/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Bki>> GetBki(int id)
        {
            var bki = await _context.Bkis
                .Include(b => b.BkiStatus)
                .FirstOrDefaultAsync(b => b.BkiId == id);

            if (bki == null)
            {
                return NotFound();
            }

            return bki;
        }

        // POST: api/bki
        [HttpPost]
        public async Task<ActionResult<Bki>> PostBki(Bki bki)
        {
            _context.Bkis.Add(bki);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBki), new { id = bki.BkiId }, bki);
        }

        // PUT: api/bki/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBki(int id, Bki bki)
        {
            if (id != bki.BkiId)
            {
                return BadRequest();
            }

            _context.Entry(bki).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BkiExists(id))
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

        // DELETE: api/bki/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBki(int id)
        {
            var bki = await _context.Bkis.FindAsync(id);
            if (bki == null)
            {
                return NotFound();
            }

            _context.Bkis.Remove(bki);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BkiExists(int id)
        {
            return _context.Bkis.Any(e => e.BkiId == id);
        }
    }
}
