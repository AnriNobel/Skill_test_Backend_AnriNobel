using System.ComponentModel.DataAnnotations;

namespace PerpustakaanOnline.Api.Models
{
    public class BorrowRecord
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public Guid UserId { get; set; }
        public User User { get; set; }
        [Required]
        public Guid BookId { get; set; }
        public Book Book { get; set; }
        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
    }
}
