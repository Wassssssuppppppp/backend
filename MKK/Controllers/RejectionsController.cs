using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MKK.Data;
using MKK.Models;

namespace MKK.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RejectionsController : ControllerBase
    {
        private readonly LoanDbContext _context;

        public RejectionsController(LoanDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetRejections()
        {
            var rejections = await _context.Rejections
                .Include(r => r.RejectionStatus)
                .Include(r => r.LoanApplication)
                    .ThenInclude(la => la.Borrower)
                .ToListAsync();

            var result = rejections.Select(r => new
            {
                r.LoanId,
                r.RejectionDate,
                RejectionStatusName = r.RejectionStatus != null ? r.RejectionStatus.StatusName : null,
                BorrowerFio = r.LoanApplication.Borrower.Fio,
                LoanAmount = r.LoanApplication.LoanAmount
            });

            return Ok(result);
        }
    }
}
