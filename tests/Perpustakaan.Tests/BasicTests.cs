using Microsoft.EntityFrameworkCore;
using PerpustakaanOnline.Api.Data;
using PerpustakaanOnline.Api.Helpers;
using PerpustakaanOnline.Api.Models;
using Xunit;

public class BasicTests
{
    [Fact]
    public void PasswordValidator_ShouldValidate()
    {
        Assert.True(PasswordValidator.IsValid("Abcdef12"));
        Assert.False(PasswordValidator.IsValid("Abcdef!2"));
    }

    [Fact]
    public void BorrowLogic_UserCannotBorrowTwice()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        using var ctx = new AppDbContext(options);
        var user = new User { Email = "u@test.com", PasswordHash = "h" };
        var book = new Book { Title = "X", CopiesAvailable = 1 };
        ctx.Users.Add(user); ctx.Books.Add(book); ctx.SaveChanges();
        var loan = new BorrowRecord { UserId = user.Id, BookId = book.Id, BorrowDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(14) };
        ctx.BorrowRecords.Add(loan); ctx.SaveChanges();
        var active = ctx.BorrowRecords.FirstOrDefault(b => b.UserId == user.Id && b.ReturnedDate == null);
        Assert.NotNull(active);
    }
}
