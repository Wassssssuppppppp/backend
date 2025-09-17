using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.DTO;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppraisersController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public AppraisersController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/Appraisers
        [HttpGet]
        public async Task<IActionResult> GetAppraisers()
        {
            var appraisers = await _context.Appraisers
                .Include(a => a.Position)
                .Select(a => new AppraiserDto
                {
                    AppraiserId = a.AppraiserId,
                    Fio = a.Fio,
                    Phone = a.Phone,
                    UserId = a.UserId,
                    PositionId = a.PositionId,
                    PositionName = a.Position != null ? a.Position.PositionName : null
                })
                .ToListAsync();

            return Ok(appraisers);
        }

        // GET: api/Appraisers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAppraiser(int id)
        {
            var appraiser = await _context.Appraisers
                .Include(a => a.Position)
                .Where(a => a.AppraiserId == id)
                .Select(a => new AppraiserDto
                {
                    AppraiserId = a.AppraiserId,
                    Fio = a.Fio,
                    Phone = a.Phone,
                    UserId = a.UserId,
                    PositionId = a.PositionId,
                    PositionName = a.Position != null ? a.Position.PositionName : null
                })
                .FirstOrDefaultAsync();

            if (appraiser == null)
                return NotFound();

            return Ok(appraiser);
        }

        // POST: api/Appraisers
        [HttpPost]
        public async Task<IActionResult> CreateAppraiser([FromBody] AppraiserDto dto)
        {
            var appraiser = new Appraiser
            {
                Fio = dto.Fio,
                Phone = dto.Phone,
                UserId = dto.UserId,
                PositionId = dto.PositionId
            };

            _context.Appraisers.Add(appraiser);
            await _context.SaveChangesAsync();

            dto.AppraiserId = appraiser.AppraiserId;

            return CreatedAtAction(nameof(GetAppraiser), new { id = appraiser.AppraiserId }, dto);
        }

        // PUT: api/Appraisers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAppraiser(int id, [FromBody] AppraiserDto dto)
        {
            if (id != dto.AppraiserId)
                return BadRequest("ID не совпадает");

            var appraiser = await _context.Appraisers.FindAsync(id);
            if (appraiser == null)
                return NotFound();

            appraiser.Fio = dto.Fio;
            appraiser.Phone = dto.Phone;
            appraiser.UserId = dto.UserId;
            appraiser.PositionId = dto.PositionId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Appraisers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppraiser(int id)
        {
            var appraiser = await _context.Appraisers.FindAsync(id);
            if (appraiser == null)
                return NotFound();

            _context.Appraisers.Remove(appraiser);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Appraisers/positions
        [HttpGet("positions")]
        public async Task<IActionResult> GetPositions()
        {
            var positions = await _context.AppraiserPositions
                .Select(p => new AppraiserPositionDto
                {
                    PositionId = p.PositionId,
                    PositionName = p.PositionName
                })
                .ToListAsync();

            return Ok(positions);
        }
    }
}
