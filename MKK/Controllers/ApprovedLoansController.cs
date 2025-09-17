using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Models;
using MKK.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApprovedLoansController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public ApprovedLoansController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/approvedloans
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ApprovedLoanDto>), 200)]
        public async Task<ActionResult<IEnumerable<ApprovedLoanDto>>> GetApprovedLoans()
        {
            var approvedLoans = await _context.ApprovedLoans
                .Include(a => a.Loan)
                .ThenInclude(loan => loan.LoanTerms)
                .Include(a => a.ApprovedLoanStatus)
                .Select(a => new ApprovedLoanDto
                {
                    BorrowerFio = a.Loan.Borrower.Fio,
                    LoanTerm = a.Loan.LoanTerms.LoanTerm,
                    InterestRate = a.Loan.LoanTerms.InterestRate,
                    ApprovalDate = a.ApprovalDate, 
                    LoanAmount = a.LoanAmount,
                    ApprovedLoanStatus = a.ApprovedLoanStatus.StatusName
                })
                .ToListAsync();

            if (approvedLoans == null || !approvedLoans.Any())
            {
                return NotFound("Нет одобренных заявок.");
            }

            return Ok(approvedLoans);
        }

        // GET: api/approvedloans/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApprovedLoanDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApprovedLoanDto>> GetApprovedLoan(int id)
        {
            var approvedLoan = await _context.ApprovedLoans
                .Include(a => a.Loan)
                .ThenInclude(loan => loan.LoanTerms)
                .Include(a => a.ApprovedLoanStatus)
                .Where(a => a.LoanId == id)
                .Select(a => new ApprovedLoanDto
                {
                    BorrowerFio = a.Loan.Borrower.Fio,
                    LoanTerm = a.Loan.LoanTerms.LoanTerm,
                    InterestRate = a.Loan.LoanTerms.InterestRate,
                    ApprovalDate = a.ApprovalDate, 
                    LoanAmount = a.LoanAmount,
                    ApprovedLoanStatus = a.ApprovedLoanStatus.StatusName
                })
                .FirstOrDefaultAsync();

            if (approvedLoan == null)
            {
                return NotFound("Заем не найден.");
            }

            return Ok(approvedLoan);
        }


        // POST: api/approvedloans
        [HttpPost]
        [ProducesResponseType(typeof(ApprovedLoan), 201)]
        public async Task<ActionResult<ApprovedLoan>> PostApprovedLoan(ApprovedLoan approvedLoan)
        {
            _context.ApprovedLoans.Add(approvedLoan);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetApprovedLoan), new { id = approvedLoan.LoanId }, approvedLoan);
        }

        // PUT: api/approvedloans/5
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> PutApprovedLoan(int id, ApprovedLoan approvedLoan)
        {
            if (id != approvedLoan.LoanId)
            {
                return BadRequest();
            }

            _context.Entry(approvedLoan).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ApprovedLoanExists(id))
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

        // DELETE: api/approvedloans/5
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteApprovedLoan(int id)
        {
            var approvedLoan = await _context.ApprovedLoans.FindAsync(id);
            if (approvedLoan == null)
            {
                return NotFound();
            }

            _context.ApprovedLoans.Remove(approvedLoan);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ApprovedLoanExists(int id)
        {
            return _context.ApprovedLoans.Any(e => e.LoanId == id);
        }
    }
}
