using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Utils;

namespace LibraryManagementSystem.Models
{
    public class Members
    {
        [Key]
        public int MemberId { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }
        [MaxLength(50)]
        public string LastName { get; set; }
        [Required]
        [MaxLength(250)]
        [EmailValidator(ErrorMessage = "Invalid Email Format")]
        public string Email { get; set; }
        [Required]
        [MaxLength(100)]
        public string CellNumber { get; set; }
        [MaxLength(500)]
        public string Address { get; set; }
        public DateTime MembershipDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true; // To continue a member or discontinue, we will use this flag
        public int LibraryId {  get; set; }
       // public Library Library { get; set; }
    }
}
