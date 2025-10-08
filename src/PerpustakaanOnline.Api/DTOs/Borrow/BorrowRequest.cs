using System.ComponentModel.DataAnnotations;

namespace PerpustakaanOnline.Api.DTOs.Borrow
{
    public class BorrowRequest
    {
        [Required]
        public Guid BookId { get; set; }
    }
}
