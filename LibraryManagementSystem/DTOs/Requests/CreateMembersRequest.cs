using LibraryManagementSystem.Utils;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Requests
{
    public class CreateMembersRequest
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; }
        
        public string LastName { get; set; }
         
        public string Email { get; set; }
        
        public string CellNumber { get; set; }
        
        public string Address { get; set; }
        public DateTime MembershipDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true; // To continue a member or discontinue, we will use this flag
        public int LibraryId { get; set; }

    }
}
