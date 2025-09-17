using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanApplicationStatusesController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public LoanApplicationStatusesController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/loanapplicationstatuses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanApplicationStatus>>> GetLoanApplicationStatuses()
        {
            return await _context.LoanApplicationStatuses.ToListAsync();
        }

        // GET: api/loanapplicationstatuses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LoanApplicationStatus>> GetLoanApplicationStatus(int id)
        {
            var loanApplicationStatus = await _context.LoanApplicationStatuses.FindAsync(id);

            if (loanApplicationStatus == null)
            {
                return NotFound();
            }

            return loanApplicationStatus;
        }

        // POST: api/loanapplicationstatuses
        [HttpPost]
        public async Task<ActionResult<LoanApplicationStatus>> PostLoanApplicationStatus(LoanApplicationStatus loanApplicationStatus)
        {
            _context.LoanApplicationStatuses.Add(loanApplicationStatus);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLoanApplicationStatus), new { id = loanApplicationStatus.LoanApplicationStatusId }, loanApplicationStatus);
        }

        // PUT: api/loanapplicationstatuses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLoanApplicationStatus(int id, LoanApplicationStatus loanApplicationStatus)
        {
            if (id != loanApplicationStatus.LoanApplicationStatusId)
            {
                return BadRequest();
            }

            _context.Entry(loanApplicationStatus).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoanApplicationStatusExists(id))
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

        // DELETE: api/loanapplicationstatuses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoanApplicationStatus(int id)
        {
            var loanApplicationStatus = await _context.LoanApplicationStatuses.FindAsync(id);
            if (loanApplicationStatus == null)
            {
                return NotFound();
            }

            _context.LoanApplicationStatuses.Remove(loanApplicationStatus);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LoanApplicationStatusExists(int id)
        {
            return _context.LoanApplicationStatuses.Any(e => e.LoanApplicationStatusId == id);
        }
    }
}
