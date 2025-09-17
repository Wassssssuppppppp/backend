using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;
using MKK.DTO;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanApplicationsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public LoanApplicationsController(LoanDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoanApplicationDto>>> Get()
        {
            var result = await _context.LoanApplications
                .Include(x => x.Borrower)
                .Include(x => x.Car)
                .Include(x => x.LoanTerms)
                .Include(x => x.LoanApplicationStatus)
                .Select(x => new LoanApplicationDto
                {
                    LoanId = x.LoanId,
                    LoanAmount = x.LoanAmount,
                    SubmissionDate = x.SubmissionDate,
                    BorrowerFio = x.Borrower.Fio,
                    CarModel = x.Car.Model,
                    StatusName = x.LoanApplicationStatus.StatusName,
                    LoanTerm = x.LoanTerms.LoanTerm,
                    InterestRate = x.LoanTerms.InterestRate
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("borrowers")]
        public async Task<ActionResult> GetBorrowers()
        {
            var borrowers = await _context.Borrowers
                .Select(b => new { b.BorrowerId, b.Fio })
                .ToListAsync();
            return Ok(borrowers);
        }

        [HttpGet("loanterms")]
        public async Task<ActionResult> GetLoanTerms()
        {
            var terms = await _context.LoanTerms
                .Select(t => new { t.LoanTermsId, t.LoanTerm, t.InterestRate })
                .ToListAsync();
            return Ok(terms);
        }

        [HttpGet("cars")]
        public async Task<ActionResult> GetCars()
        {
            var cars = await _context.CarRegistries
                .Select(c => new { c.CarId, c.Model })
                .ToListAsync();
            return Ok(cars);
        }

        [HttpGet("statuses")]
        public async Task<ActionResult> GetStatuses()
        {
            var statuses = await _context.LoanApplicationStatuses
                .Select(s => new { s.LoanApplicationStatusId, s.StatusName })
                .ToListAsync();
            return Ok(statuses);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLoanApplicationDto dto)
        {
            if (!await _context.Borrowers.AnyAsync(b => b.BorrowerId == dto.BorrowerId))
                return BadRequest("Заемщик не найден.");

            if (!await _context.LoanTerms.AnyAsync(t => t.LoanTermsId == dto.LoanTermsId))
                return BadRequest("Условия займа не найдены.");

            if (!await _context.CarRegistries.AnyAsync(c => c.CarId == dto.CarId))
                return BadRequest("Автомобиль не найден.");

            if (!await _context.LoanApplicationStatuses.AnyAsync(s => s.LoanApplicationStatusId == dto.LoanApplicationStatusId))
                return BadRequest("Статус заявки не найден.");

            var application = new LoanApplication
            {
                LoanAmount = dto.LoanAmount,
                SubmissionDate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc),
                BorrowerId = dto.BorrowerId,
                LoanTermsId = dto.LoanTermsId,
                CarId = dto.CarId,
                AdministratorId = 1,
                AssistantId = 1,
                LoanApplicationStatusId = dto.LoanApplicationStatusId
            };

            _context.LoanApplications.Add(application);
            await _context.SaveChangesAsync();

            return Ok(new { application.LoanId });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _context.LoanApplications.FindAsync(id);
            if (loan == null)
                return NotFound();

            _context.LoanApplications.Remove(loan);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("approve/{id}")]
        public async Task<IActionResult> ApproveLoanApplication(int id)
        {
            try
            {
                var loan = await _context.LoanApplications.FindAsync(id);
                if (loan == null)
                    return NotFound("Заявка не найдена.");

                loan.LoanApplicationStatusId = 2; // Одобрено
                loan.SubmissionDate = DateTime.SpecifyKind(loan.SubmissionDate, DateTimeKind.Utc);

                var approvedLoan = new ApprovedLoan
                {
                    LoanId = loan.LoanId,
                    LoanAmount = loan.LoanAmount,
                    ApprovalDate = DateTime.UtcNow, // ← исправлено
                    ApprovedLoanStatusId = 2 // Активен
                };

                _context.ApprovedLoans.Add(approvedLoan);
                _context.Entry(loan).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok("Успешно одобрено.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка сервера: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }
        }

        [HttpPatch("reject/{id}")]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var loan = await _context.LoanApplications.FindAsync(id);
                if (loan == null)
                    return NotFound("Заявка не найдена.");

                loan.LoanApplicationStatusId = 3; // Отклонено
                loan.SubmissionDate = DateTime.SpecifyKind(loan.SubmissionDate, DateTimeKind.Utc);

                var rejection = new Rejection
                {
                    LoanId = loan.LoanId,
                    RejectionDate = DateTime.UtcNow // ← исправлено
                };

                _context.Rejections.Add(rejection);
                _context.Entry(loan).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Ok("Заявка отклонена.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка сервера: {ex.Message} | Inner: {ex.InnerException?.Message}");
            }
        }
    }
}
