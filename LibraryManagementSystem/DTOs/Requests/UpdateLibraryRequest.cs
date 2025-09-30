namespace LibraryManagementSystem.DTOs.Requests
{
    public class UpdateLibraryRequest
    {
        public int LibraryId { get; set; }
        public string BranchName { get; set; } // In case of one or more branches 
        public string Address { get; set; } // Physical or virtual address
        public bool IsActive { get; set; } = true;
    }
}
