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
    public class PaymentsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public PaymentsController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/payments
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PaymentDto>), 200)]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPayments()
        {
            var payments = await _context.Payments
                .Include(p => p.Loan)                      
                    .ThenInclude(loan => loan.Loan)        
                    .ThenInclude(application => application.Borrower) 
                .Select(p => new PaymentDto
                {
                    BorrowerFio = p.Loan.Loan.Borrower.Fio,
                    PaymentAmount = p.PaymentAmount,
                    PaymentDate = p.PaymentDate.ToDateTime(new TimeOnly(0, 0)), 
                    LoanId = p.Loan.LoanId.ToString()
                })
                .ToListAsync();

            if (payments == null || !payments.Any())
            {
                return NotFound("Нет платежей.");
            }

            return Ok(payments);
        }

        // GET: api/payments/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PaymentDto), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<PaymentDto>> GetPayment(int id)
        {
            var payment = await _context.Payments
                .Include(p => p.Loan)
                    .ThenInclude(loan => loan.Loan)
                    .ThenInclude(application => application.Borrower)
                .Where(p => p.PaymentId == id)
                .Select(p => new PaymentDto
                {
                    BorrowerFio = p.Loan.Loan.Borrower.Fio,
                    PaymentAmount = p.PaymentAmount,
                    PaymentDate = p.PaymentDate.ToDateTime(new TimeOnly(0, 0)), 
                    LoanId = p.Loan.LoanId.ToString()
                })
                .FirstOrDefaultAsync();

            if (payment == null)
            {
                return NotFound("Платеж не найден.");
            }

            return Ok(payment);
        }
    }
}
