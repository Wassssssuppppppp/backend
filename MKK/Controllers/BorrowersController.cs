using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.DTOs;
using MKK.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowersController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public BorrowersController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/borrowers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowerDto>>> Get()
        {
            var borrowers = await _context.Borrowers
                .Include(b => b.Bki)
                    .ThenInclude(bki => bki.BkiStatus)
                .Include(b => b.LoanApplications)
                    .ThenInclude(la => la.Car)
                .Select(b => new BorrowerDto
                {
                    BorrowerId = b.BorrowerId,
                    Fio = b.Fio,
                    Phone = b.Phone,
                    PassportDetails = b.PassportDetails,
                    BkiId = b.BkiId,
                    BkiStatus = b.Bki.BkiStatus != null ? b.Bki.BkiStatus.StatusName : "—",
                    HasLoan = b.LoanApplications.Any(),
                    CollateralCarModel = b.LoanApplications
                        .OrderByDescending(la => la.SubmissionDate)
                        .Select(la => la.Car.Model)
                        .FirstOrDefault() ?? "—"
                })
                .ToListAsync();

            return Ok(borrowers);
        }

        // GET: api/borrowers/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowerDto>> Get(int id)
        {
            var b = await _context.Borrowers
                .Include(b => b.Bki)
                    .ThenInclude(bki => bki.BkiStatus)
                .Include(b => b.LoanApplications)
                    .ThenInclude(la => la.Car)
                .Where(b => b.BorrowerId == id)
                .Select(b => new BorrowerDto
                {
                    BorrowerId = b.BorrowerId,
                    Fio = b.Fio,
                    Phone = b.Phone,
                    PassportDetails = b.PassportDetails,
                    BkiId = b.BkiId,
                    BkiStatus = b.Bki.BkiStatus != null ? b.Bki.BkiStatus.StatusName : "—",
                    HasLoan = b.LoanApplications.Any(),
                    CollateralCarModel = b.LoanApplications
                        .OrderByDescending(la => la.SubmissionDate)
                        .Select(la => la.Car.Model)
                        .FirstOrDefault() ?? "—"
                })
                .FirstOrDefaultAsync();

            if (b == null) return NotFound();

            return Ok(b);
        }

        // POST: api/borrowers
        [HttpPost]
        public async Task<IActionResult> Create(BorrowerCreateUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Fio))
                return BadRequest("Поле ФИО обязательно для заполнения");
            if (string.IsNullOrWhiteSpace(dto.PassportDetails))
                return BadRequest("Поле Паспорт обязательно для заполнения");
            if (!dto.BkiId.HasValue)
                return BadRequest("Поле BkiId обязательно для заполнения");
            var bkiExists = await _context.Bkis.AnyAsync(b => b.BkiId == dto.BkiId.Value);
            if (!bkiExists)
                return BadRequest($"BkiId {dto.BkiId.Value} не существует");

            var borrower = new Borrower
            {
                Fio = dto.Fio,
                Phone = dto.Phone,
                PassportDetails = dto.PassportDetails,
                BkiId = dto.BkiId.Value
            };

            _context.Borrowers.Add(borrower);
            await _context.SaveChangesAsync();

            return Ok(borrower.BorrowerId);
        }



        // PUT: api/borrowers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BorrowerCreateUpdateDto dto)
        {
            if (!dto.BorrowerId.HasValue || id != dto.BorrowerId.Value)
                return BadRequest("ID не совпадает");

            var borrower = await _context.Borrowers.FindAsync(id);
            if (borrower == null) return NotFound();

            borrower.Fio = dto.Fio;
            borrower.Phone = dto.Phone;
            borrower.PassportDetails = dto.PassportDetails;

            if (dto.BkiId.HasValue)
            {
                // Проверяем существование BkiId при обновлении
                var bkiExists = await _context.Bkis.AnyAsync(b => b.BkiId == dto.BkiId.Value);
                if (!bkiExists)
                    return BadRequest($"BkiId {dto.BkiId.Value} не существует");

                borrower.BkiId = dto.BkiId.Value;
            }

            _context.Entry(borrower).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/borrowers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var borrower = await _context.Borrowers.FindAsync(id);
            if (borrower == null) return NotFound();

            _context.Borrowers.Remove(borrower);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
