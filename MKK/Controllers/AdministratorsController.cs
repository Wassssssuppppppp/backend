using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.DTO;
using MKK.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministratorsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public AdministratorsController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/administrators
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdministratorDto>>> GetAdministrators()
        {
            var admins = await _context.Administrators
                .Include(a => a.Position)
                .Select(a => new AdministratorDto
                {
                    AdministratorId = a.AdministratorId,
                    Fio = a.Fio,
                    Phone = a.Phone,
                    PositionId = a.PositionId,
                    PositionName = a.Position != null ? a.Position.PositionName : null
                })
                .ToListAsync();

            return Ok(admins);
        }

        // GET: api/administrators/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AdministratorDto>> GetAdministrator(int id)
        {
            var admin = await _context.Administrators
                .Include(a => a.Position)
                .Where(a => a.AdministratorId == id)
                .Select(a => new AdministratorDto
                {
                    AdministratorId = a.AdministratorId,
                    Fio = a.Fio,
                    Phone = a.Phone,
                    PositionId = a.PositionId,
                    PositionName = a.Position != null ? a.Position.PositionName : null
                })
                .FirstOrDefaultAsync();

            if (admin == null)
                return NotFound();

            return Ok(admin);
        }

        // POST: api/administrators
        [HttpPost]
        public async Task<ActionResult<AdministratorDto>> CreateAdministrator(AdministratorDto dto)
        {
            var admin = new Administrator
            {
                Fio = dto.Fio,
                Phone = dto.Phone,
                PositionId = dto.PositionId
            };

            _context.Administrators.Add(admin);
            await _context.SaveChangesAsync();

            dto.AdministratorId = admin.AdministratorId;
            return CreatedAtAction(nameof(GetAdministrator), new { id = admin.AdministratorId }, dto);
        }

        // PUT: api/administrators/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdministrator(int id, AdministratorDto dto)
        {
            if (id != dto.AdministratorId)
                return BadRequest();

            var admin = await _context.Administrators.FindAsync(id);
            if (admin == null)
                return NotFound();

            admin.Fio = dto.Fio;
            admin.Phone = dto.Phone;
            admin.PositionId = dto.PositionId;

            _context.Entry(admin).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Administrators.Any(a => a.AdministratorId == id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/administrators/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdministrator(int id)
        {
            var admin = await _context.Administrators.FindAsync(id);
            if (admin == null)
                return NotFound();

            _context.Administrators.Remove(admin);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/administrators/positions
        [HttpGet("positions")]
        public async Task<IActionResult> GetPositions()
        {
            var positions = await _context.AdministratorPositions
                .Select(p => new {
                    p.PositionId,
                    p.PositionName
                })
                .ToListAsync();

            return Ok(positions);
        }
    }
}
