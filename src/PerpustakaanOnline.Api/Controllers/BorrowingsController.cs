using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanOnline.Api.Data;
using PerpustakaanOnline.Api.DTOs.Borrow;
using PerpustakaanOnline.Api.Models;

namespace PerpustakaanOnline.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BorrowingsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public BorrowingsController(AppDbContext ctx) { _ctx = ctx; }

        private Guid CurrentUserId() { var id = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value; return Guid.Parse(id); }

        [HttpGet("me")]
        public async Task<IActionResult> MyBorrowing()
        {
            var userId = CurrentUserId();
            var active = await _ctx.BorrowRecords.Include(b => b.Book).Where(b => b.UserId == userId && b.ReturnedDate == null).FirstOrDefaultAsync();
            if (active == null) return Ok(new { message = "No active borrowing." });
            return Ok(active);
        }

        [HttpPost]
        public async Task<IActionResult> Borrow([FromBody] BorrowRequest req)
        {
            var userId = CurrentUserId();
            var activeLoan = await _ctx.BorrowRecords.FirstOrDefaultAsync(b => b.UserId == userId && b.ReturnedDate == null);
            if (activeLoan != null) return BadRequest(new { message = "You already have an active loan. Return it before borrowing another book." });

            var book = await _ctx.Books.FirstOrDefaultAsync(b => b.Id == req.BookId);
            if (book == null) return NotFound(new { message = "Book not found." });
            if (book.CopiesAvailable <= 0) return BadRequest(new { message = "Book not available." });

            var borrow = new BorrowRecord { UserId = userId, BookId = book.Id, BorrowDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(14) };
            book.CopiesAvailable -= 1;
            _ctx.BorrowRecords.Add(borrow);
            await _ctx.SaveChangesAsync();
            return Ok(borrow);
        }

        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook()
        {
            var userId = CurrentUserId();
            var loan = await _ctx.BorrowRecords.Include(b => b.Book).FirstOrDefaultAsync(b => b.UserId == userId && b.ReturnedDate == null);
            if (loan == null) return BadRequest(new { message = "No active loan to return." });
            loan.ReturnedDate = DateTime.UtcNow;
            loan.Book.CopiesAvailable += 1;
            await _ctx.SaveChangesAsync();
            return Ok(new { message = "Returned successfully." });
        }
    }
}
