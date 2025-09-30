using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Requests
{
    public class CreateBooksRequest
    {
        public int BookId { get; set; }
       
        public string Title { get; set; }
        
        public string ISBN { get; set; }
        
        public string Publisher { get; set; }
        public int? PublishedYear { get; set; }
       
        public string Description { get; set; }
       
        public string Category { get; set; }
       
        public double Price { get; set; }
        public int Edition { get; set; }
        public bool IsActive { get; set; } = true;
        public int LibraryId { get; set; }
    }
}
