using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.DTO;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssistantsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public AssistantsController(LoanDbContext context)
        {
            _context = context;
        }

        // GET: api/Assistants
        [HttpGet]
        public async Task<IActionResult> GetAssistants()
        {
            var assistants = await _context.Assistants
                .Include(a => a.Position)
                .Select(a => new AssistantDto
                {
                    AssistantId = a.AssistantId,
                    Fio = a.Fio,
                    Phone = a.Phone,
                    UserId = a.UserId,
                    PositionId = a.PositionId,
                    PositionName = a.Position != null ? a.Position.PositionName : null
                })
                .ToListAsync();

            return Ok(assistants);
        }

        // GET: api/Assistants/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAssistant(int id)
        {
            var assistant = await _context.Assistants
                .Include(a => a.Position)
                .Where(a => a.AssistantId == id)
                .Select(a => new AssistantDto
                {
                    AssistantId = a.AssistantId,
                    Fio = a.Fio,
                    Phone = a.Phone,
                    UserId = a.UserId,
                    PositionId = a.PositionId,
                    PositionName = a.Position != null ? a.Position.PositionName : null
                }).FirstOrDefaultAsync();

            if (assistant == null)
                return NotFound();

            return Ok(assistant);
        }

        // POST: api/Assistants
        [HttpPost]
        public async Task<IActionResult> CreateAssistant([FromBody] AssistantDto dto)
        {
            var assistant = new Assistant
            {
                Fio = dto.Fio,
                Phone = dto.Phone,
                UserId = dto.UserId,
                PositionId = dto.PositionId
            };

            _context.Assistants.Add(assistant);
            await _context.SaveChangesAsync();

            dto.AssistantId = assistant.AssistantId;

            return CreatedAtAction(nameof(GetAssistant), new { id = assistant.AssistantId }, dto);
        }

        // PUT: api/Assistants/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAssistant(int id, [FromBody] AssistantDto dto)
        {
            if (id != dto.AssistantId)
                return BadRequest("ID не совпадает");

            var assistant = await _context.Assistants.FindAsync(id);
            if (assistant == null)
                return NotFound();

            assistant.Fio = dto.Fio;
            assistant.Phone = dto.Phone;
            assistant.UserId = dto.UserId;
            assistant.PositionId = dto.PositionId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("positions")]
        public async Task<IActionResult> GetPositions()
        {
            var positions = await _context.Positions.ToListAsync();
            return Ok(positions);
        }

        // DELETE: api/Assistants/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAssistant(int id)
        {
            var assistant = await _context.Assistants.FindAsync(id);
            if (assistant == null)
                return NotFound();

            _context.Assistants.Remove(assistant);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
