using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.DTOs.Response;

namespace LibraryManagementSystem.Services.Interfaces
{
    public interface IMembers
    {
        Task<IEnumerable<MembersResponse>> GetAllAsync();
        Task<MembersResponse> GetByIdAsync(int id);
        Task<MembersResponse> CreateAsync(CreateMembersRequest request);
        Task<MembersResponse> UpdateAsync(UpdateMembersRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
