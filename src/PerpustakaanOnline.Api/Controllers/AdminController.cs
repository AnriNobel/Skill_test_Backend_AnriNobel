using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanOnline.Api.Data;

namespace PerpustakaanOnline.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public AdminController(AppDbContext ctx) { _ctx = ctx; }

        [HttpGet("borrowings/late")]
        public async Task<IActionResult> GetLateBorrowings()
        {
            var today = DateTime.UtcNow;
            var late = await _ctx.BorrowRecords.Include(b => b.Book).Include(b => b.User)
                .Where(b => b.DueDate < today && b.ReturnedDate == null)
                .ToListAsync();
            return Ok(late);
        }

        [HttpGet("borrowings/active")]
        public async Task<IActionResult> GetActiveBorrowings()
        {
            var active = await _ctx.BorrowRecords.Include(b => b.Book).Include(b => b.User)
                .Where(b => b.ReturnedDate == null)
                .ToListAsync();
            return Ok(active);
        }
    }
}
