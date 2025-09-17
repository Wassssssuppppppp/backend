using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;
using System;
using System.Threading.Tasks;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExtendedLoanApplicationsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public ExtendedLoanApplicationsController(LoanDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFullLoanApplicationDto dto)
        {
            // Валидация входных данных (простейшая)
            if (string.IsNullOrWhiteSpace(dto.BorrowerFio) ||
                string.IsNullOrWhiteSpace(dto.BorrowerPhone) ||
                string.IsNullOrWhiteSpace(dto.BorrowerPassportDetails) ||
                string.IsNullOrWhiteSpace(dto.CarModel) ||
                string.IsNullOrWhiteSpace(dto.CarVinCode) ||
                dto.CarYearOfProduction <= 0 ||
                dto.LoanAmount <= 0 ||
                dto.LoanTermMonths <= 0 ||
                dto.InterestRate <= 0)
            {
                return BadRequest("Заполните все обязательные поля корректно.");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Проверяем необходимые справочники и связанные записи
                var bki = await _context.Bkis.FirstOrDefaultAsync();
                if (bki == null)
                    return BadRequest("Статус BKI не найден. Добавьте записи в справочник BKI.");

                var appraiser = await _context.Appraisers.FirstOrDefaultAsync();
                if (appraiser == null)
                    return BadRequest("Оценщик не найден. Добавьте хотя бы одного оценщика.");

                var administrator = await _context.Administrators.FirstOrDefaultAsync();
                if (administrator == null)
                    return BadRequest("Администратор не найден. Добавьте хотя бы одного администратора.");

                var assistant = await _context.Assistants.FirstOrDefaultAsync();
                if (assistant == null)
                    return BadRequest("Ассистент не найден. Добавьте хотя бы одного ассистента.");

                var loanStatus = await _context.LoanApplicationStatuses.FirstOrDefaultAsync();
                if (loanStatus == null)
                    return BadRequest("Статус заявки не найден. Добавьте записи в справочник статусов заявок.");

                // Проверяем уникальность VIN
                bool vinExists = await _context.CarRegistries.AnyAsync(c => c.VinCode == dto.CarVinCode);
                if (vinExists)
                    return BadRequest($"Автомобиль с VIN-кодом {dto.CarVinCode} уже зарегистрирован.");

                // Создаем заемщика
                var borrower = new Borrower
                {
                    Fio = dto.BorrowerFio,
                    Phone = dto.BorrowerPhone,
                    PassportDetails = dto.BorrowerPassportDetails,
                    BkiId = bki.BkiId
                };
                _context.Borrowers.Add(borrower);
                await _context.SaveChangesAsync();

                // Создаем автомобиль
                var car = new CarRegistry
                {
                    Model = dto.CarModel,
                    YearOfProduction = dto.CarYearOfProduction,
                    VinCode = dto.CarVinCode,
                    Cost = dto.LoanAmount, 
                    AppraiserId = appraiser.AppraiserId,
                    CarStatusId = 2 
                };
                _context.CarRegistries.Add(car);
                await _context.SaveChangesAsync();

                // Создаем условия займа
                var loanTerms = new LoanTerms
                {
                    InterestRate = dto.InterestRate,
                    LoanTerm = dto.LoanTermMonths
                };
                _context.LoanTerms.Add(loanTerms);
                await _context.SaveChangesAsync();

                // Создаем заявку на займ
                var loanApplication = new LoanApplication
                {
                    LoanAmount = dto.LoanAmount,
                    SubmissionDate = DateTime.UtcNow,
                    BorrowerId = borrower.BorrowerId,
                    LoanTermsId = loanTerms.LoanTermsId,
                    CarId = car.CarId,
                    AdministratorId = administrator.AdministratorId,
                    AssistantId = assistant.AssistantId,
                    LoanApplicationStatusId = loanStatus.LoanApplicationStatusId
                };
                _context.LoanApplications.Add(loanApplication);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { LoanApplicationId = loanApplication.LoanId });
            }
            catch (DbUpdateException dbEx)
            {
                await transaction.RollbackAsync();
                var inner = dbEx.InnerException != null ? dbEx.InnerException.Message : "Нет подробностей";
                return StatusCode(500, $"Ошибка при сохранении в базе: {dbEx.Message} | Inner: {inner}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                var inner = ex.InnerException != null ? ex.InnerException.Message : "Нет подробностей";
                return StatusCode(500, $"Ошибка сервера: {ex.Message} | Inner: {inner}");
            }
        }
    }

    public class CreateFullLoanApplicationDto
    {
        public string BorrowerFio { get; set; }
        public string BorrowerPhone { get; set; }
        public string BorrowerPassportDetails { get; set; }

        public string CarModel { get; set; }
        public int CarYearOfProduction { get; set; }
        public string CarVinCode { get; set; }

        public decimal LoanAmount { get; set; }
        public int LoanTermMonths { get; set; }
        public decimal InterestRate { get; set; }
    }
}
