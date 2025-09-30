using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Library
    {
        [Key]
        public int LibraryId { get; set; }
        [Required]
        [MaxLength(250)]
        public string BranchName { get; set; } // In case of one or more branches
       
        [MaxLength(500)]
        public string Address { get; set; } // Physical or virtual address
        public bool IsActive { get; set; } = true; // To continue/discontinue a branch, we will use this flag
       // public ICollection<Books> Books { get; set; }
    }
}
