using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.DTOs.Response;

namespace LibraryManagementSystem.Services.Interfaces
{ 
    public interface ILibrary
    {
        Task<IEnumerable<LibraryResponse>> GetAllAsync();
        Task<LibraryResponse> GetByIdAsync(int id);
        Task<LibraryResponse> CreateAsync(CreateLibraryRequest request);
        Task<LibraryResponse> UpdateAsync(UpdateLibraryRequest request);
        Task<bool> DeleteAsync(int id);
    }

}
