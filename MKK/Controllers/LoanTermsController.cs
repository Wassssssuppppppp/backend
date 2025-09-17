using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanTermsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public LoanTermsController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/loanterms
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanTerms>>> GetLoanTerms()
        {
            return await _context.LoanTerms.ToListAsync();
        }

        // GET: api/loanterms/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LoanTerms>> GetLoanTerm(int id)
        {
            var loanTerm = await _context.LoanTerms.FindAsync(id);

            if (loanTerm == null)
            {
                return NotFound();
            }

            return loanTerm;
        }

        // POST: api/loanterms
        [HttpPost]
        public async Task<ActionResult<LoanTerms>> PostLoanTerm(LoanTerms loanTerm)
        {
            _context.LoanTerms.Add(loanTerm);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLoanTerm), new { id = loanTerm.LoanTermsId }, loanTerm);
        }

        // PUT: api/loanterms/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLoanTerm(int id, LoanTerms loanTerm)
        {
            if (id != loanTerm.LoanTermsId)
            {
                return BadRequest();
            }

            _context.Entry(loanTerm).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoanTermExists(id))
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

        // DELETE: api/loanterms/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoanTerm(int id)
        {
            var loanTerm = await _context.LoanTerms.FindAsync(id);
            if (loanTerm == null)
            {
                return NotFound();
            }

            _context.LoanTerms.Remove(loanTerm);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LoanTermExists(int id)
        {
            return _context.LoanTerms.Any(e => e.LoanTermsId == id);
        }
    }
}
