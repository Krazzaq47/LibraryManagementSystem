namespace LibraryManagementSystem.DTOs.Requests
{
    public class UpdateMembersRequest
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string CellNumber { get; set; }

        public string Address { get; set; }
        public DateTime MembershipDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public int LibraryId { get; set; }
    }
}
