using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;
using MKK.DTOs;

namespace MKK.Controllers
{
    [Route("api/CarRegistry/cars")]
    [ApiController]
    public class CarRegistryController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public CarRegistryController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/CarRegistry/cars
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarRegistryDto>>> GetCarRegistries()
        {
            var cars = await _context.CarRegistries
                .Include(c => c.Appraiser)
                .Include(c => c.CarStatus)
                .Include(c => c.LoanApplications)
                    .ThenInclude(la => la.Borrower)
                .Select(c => new CarRegistryDto
                {
                    CarId = c.CarId,
                    Model = c.Model,
                    VinCode = c.VinCode,
                    YearOfProduction = c.YearOfProduction,
                    Cost = c.Cost,
                    AppraiserId = c.AppraiserId,
                    CarStatusId = c.CarStatusId ?? 0,
                    Appraiser = c.Appraiser != null ? new AppraiserDto
                    {
                        AppraiserId = c.Appraiser.AppraiserId,
                        Fio = c.Appraiser.Fio ?? "—",
                        Phone = c.Appraiser.Phone ?? "—"
                    } : null,
                    CarStatus = c.CarStatus != null ? new CarStatusDto
                    {
                        CarStatusId = c.CarStatus.CarStatusId,
                        StatusName = c.CarStatus.StatusName ?? "—"
                    } : null,
                    BorrowerFio = c.LoanApplications != null && c.LoanApplications.Any()
                        ? c.LoanApplications.First().Borrower.Fio
                        : "—"
                })
                .ToListAsync();

            return Ok(cars);
        }

        // GET: api/CarRegistry/cars/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CarRegistryDto>> GetCarRegistry(int id)
        {
            var car = await _context.CarRegistries
                .Include(c => c.Appraiser)
                .Include(c => c.CarStatus)
                .Include(c => c.LoanApplications)
                    .ThenInclude(la => la.Borrower)
                .Where(c => c.CarId == id)
                .Select(c => new CarRegistryDto
                {
                    CarId = c.CarId,
                    Model = c.Model,
                    VinCode = c.VinCode,
                    YearOfProduction = c.YearOfProduction,
                    Cost = c.Cost,
                    AppraiserId = c.AppraiserId,
                    CarStatusId = c.CarStatusId ?? 0,
                    Appraiser = c.Appraiser != null ? new AppraiserDto
                    {
                        AppraiserId = c.Appraiser.AppraiserId,
                        Fio = c.Appraiser.Fio,
                        Phone = c.Appraiser.Phone
                    } : null,
                    CarStatus = c.CarStatus != null ? new CarStatusDto
                    {
                        CarStatusId = c.CarStatus.CarStatusId,
                        StatusName = c.CarStatus.StatusName
                    } : null,
                    BorrowerFio = c.LoanApplications != null && c.LoanApplications.Any()
                        ? c.LoanApplications.First().Borrower.Fio
                        : "—"
                })
                .FirstOrDefaultAsync();

            if (car == null)
                return NotFound();

            return Ok(car);
        }

        // POST: api/CarRegistry/cars
        [HttpPost]
        public async Task<ActionResult<CarRegistryDto>> CreateCarRegistry(CarRegistryDto carDto)
        {
            if (string.IsNullOrWhiteSpace(carDto.Model))
                return BadRequest("Поле Model обязательно для заполнения.");

            if (carDto.YearOfProduction <= 0)
                return BadRequest("Поле YearOfProduction должно быть больше нуля.");

            if (carDto.Cost <= 0)
                return BadRequest("Поле Cost должно быть больше нуля.");

            if (carDto.Appraiser == null || carDto.Appraiser.AppraiserId <= 0)
                return BadRequest("The Appraiser field is required.");

            if (carDto.CarStatus == null || carDto.CarStatus.CarStatusId <= 0)
                return BadRequest("The CarStatus field is required.");

            var car = new CarRegistry
            {
                Model = carDto.Model,
                VinCode = carDto.VinCode,
                YearOfProduction = carDto.YearOfProduction,
                Cost = carDto.Cost,
                AppraiserId = carDto.Appraiser.AppraiserId,
                CarStatusId = carDto.CarStatus.CarStatusId
            };

            _context.CarRegistries.Add(car);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCarRegistry), new { id = car.CarId }, carDto);
        }

        // PUT: api/CarRegistry/cars/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCarRegistry(int id, CarRegistryDto dto)
        {
            if (id != dto.CarId)
                return BadRequest();

            if (dto.Appraiser == null || dto.Appraiser.AppraiserId <= 0)
                return BadRequest(new { Appraiser = new[] { "The Appraiser field is required." } });

            if (dto.CarStatus == null || dto.CarStatus.CarStatusId <= 0)
                return BadRequest(new { CarStatus = new[] { "The CarStatus field is required." } });

            if (dto.LoanApplications == null)
                return BadRequest(new { LoanApplications = new[] { "The LoanApplications field is required." } });

            var car = await _context.CarRegistries.FindAsync(id);
            if (car == null)
                return NotFound();

            car.Model = dto.Model;
            car.VinCode = dto.VinCode;
            car.YearOfProduction = dto.YearOfProduction;
            car.Cost = dto.Cost;
            car.AppraiserId = dto.Appraiser.AppraiserId;
            car.CarStatusId = dto.CarStatus.CarStatusId;

            _context.Entry(car).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/CarRegistry/cars/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarRegistry(int id)
        {
            var car = await _context.CarRegistries.FindAsync(id);
            if (car == null)
                return NotFound();

            _context.CarRegistries.Remove(car);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
