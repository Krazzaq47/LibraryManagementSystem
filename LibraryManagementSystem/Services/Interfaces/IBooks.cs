using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.DTOs.Response;

namespace LibraryManagementSystem.Services.Interfaces
{ 
    public interface IBooks
    {
        Task<IEnumerable<BooksResponse>> GetAllAsync();
        Task<BooksResponse> GetByIdAsync(int id);
        Task<BooksResponse> CreateAsync(CreateBooksRequest request);
        Task<BooksResponse> UpdateAsync(UpdateBooksRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
