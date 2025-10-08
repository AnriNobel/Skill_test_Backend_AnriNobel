using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PerpustakaanOnline.Api.Data;
using PerpustakaanOnline.Api.Models;

namespace PerpustakaanOnline.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public BooksController(AppDbContext ctx) { _ctx = ctx; }

        [HttpGet]
        public async Task<IActionResult> GetAll() { return Ok(await _ctx.Books.ToListAsync()); }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Book book) { _ctx.Books.Add(book); await _ctx.SaveChangesAsync(); return Ok(book); }
    }
}
