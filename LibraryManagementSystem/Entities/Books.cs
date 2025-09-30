using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }
        [MaxLength(200)]
        public string ISBN { get; set; }
        [MaxLength(200)]
        public string Publisher { get; set; }
        public int? PublishedYear { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }
        [MaxLength(200)]
        public string Category { get; set; }
        [Required]
        public double Price { get; set; }
        public int Edition { get; set; }
        public bool IsActive { get; set; } = true; // To continue a book or discontinue, we will use this flag
        public Library Library { get; set; }
        public int LibraryId {  get; set; }
    }
}
