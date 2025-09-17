using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarStatusesController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public CarStatusesController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/carstatuses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarStatus>>> GetCarStatuses()
        {
            return await _context.CarStatuses.ToListAsync();
        }

        // GET: api/carstatuses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CarStatus>> GetCarStatus(int id)
        {
            var carStatus = await _context.CarStatuses.FindAsync(id);

            if (carStatus == null)
            {
                return NotFound();
            }

            return carStatus;
        }

        // POST: api/carstatuses
        [HttpPost]
        public async Task<ActionResult<CarStatus>> PostCarStatus(CarStatus carStatus)
        {
            _context.CarStatuses.Add(carStatus);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCarStatus), new { id = carStatus.CarStatusId }, carStatus);
        }

        // PUT: api/carstatuses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCarStatus(int id, CarStatus carStatus)
        {
            if (id != carStatus.CarStatusId)
            {
                return BadRequest();
            }

            _context.Entry(carStatus).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarStatusExists(id))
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

        // DELETE: api/carstatuses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarStatus(int id)
        {
            var carStatus = await _context.CarStatuses.FindAsync(id);
            if (carStatus == null)
            {
                return NotFound();
            }

            _context.CarStatuses.Remove(carStatus);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CarStatusExists(int id)
        {
            return _context.CarStatuses.Any(e => e.CarStatusId == id);
        }
    }
}
