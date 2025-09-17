using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BkiStatusesController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public BkiStatusesController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/bkistatuses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BkiStatus>>> GetBkiStatuses()
        {
            return await _context.BkiStatuses.ToListAsync();
        }

        // GET: api/bkistatuses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BkiStatus>> GetBkiStatus(int id)
        {
            var bkiStatus = await _context.BkiStatuses.FindAsync(id);

            if (bkiStatus == null)
            {
                return NotFound();
            }

            return bkiStatus;
        }

        // POST: api/bkistatuses
        [HttpPost]
        public async Task<ActionResult<BkiStatus>> PostBkiStatus(BkiStatus bkiStatus)
        {
            _context.BkiStatuses.Add(bkiStatus);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBkiStatus), new { id = bkiStatus.BkiStatusId }, bkiStatus);
        }

        // PUT: api/bkistatuses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBkiStatus(int id, BkiStatus bkiStatus)
        {
            if (id != bkiStatus.BkiStatusId)
            {
                return BadRequest();
            }

            _context.Entry(bkiStatus).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BkiStatusExists(id))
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

        // DELETE: api/bkistatuses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBkiStatus(int id)
        {
            var bkiStatus = await _context.BkiStatuses.FindAsync(id);
            if (bkiStatus == null)
            {
                return NotFound();
            }

            _context.BkiStatuses.Remove(bkiStatus);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BkiStatusExists(int id)
        {
            return _context.BkiStatuses.Any(e => e.BkiStatusId == id);
        }
    }
}
