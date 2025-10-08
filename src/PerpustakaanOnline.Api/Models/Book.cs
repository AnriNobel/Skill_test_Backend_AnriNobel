using System.ComponentModel.DataAnnotations;

namespace PerpustakaanOnline.Api.Models
{
    public class Book
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Title { get; set; }
        public string Author { get; set; }
        public int CopiesAvailable { get; set; } = 1;
    }
}
