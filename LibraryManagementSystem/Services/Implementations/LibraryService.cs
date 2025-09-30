using System.Net;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.DTOs.Response;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Implementations
{
    public class LibraryService : ILibrary
    {
        private readonly LibraryDBContext _libraryDBContext;

        public LibraryService(LibraryDBContext libraryDBContext)
        {
            _libraryDBContext = libraryDBContext;
        }
       public async Task<LibraryResponse> CreateAsync(CreateLibraryRequest request)
        {
            var library = new Library
            {
               BranchName= request.BranchName,
               Address= request.Address,
               IsActive= request.IsActive,
            };
            _libraryDBContext.Library.Add(library);

            await _libraryDBContext.SaveChangesAsync();

            return await GetByIdAsync(library.LibraryId);
        }
       
       public async Task<bool> DeleteAsync(int id)
        {
            var library = await _libraryDBContext.Library.FindAsync(id);
            if (library == null) return false;

            _libraryDBContext.Library.Remove(library);
            await _libraryDBContext.SaveChangesAsync();
            return true;
        }
       
       public async Task<IEnumerable<LibraryResponse>> GetAllAsync()
        {
            return await _libraryDBContext.Library.Select(u => new LibraryResponse
                  {
                      LibraryId= u.LibraryId,
                      BranchName= u.BranchName,
                      Address = u.Address,
                      IsActive = u.IsActive
                  })
                  .ToListAsync();
        }
      
       public async Task<LibraryResponse> GetByIdAsync(int id)
        {
            var u = await _libraryDBContext.Library 
                  .FirstOrDefaultAsync(x => x.LibraryId == id);

            if (u == null) return null;

            return new LibraryResponse
            {
                LibraryId = u.LibraryId,
                BranchName = u.BranchName,
                Address = u.Address,
                IsActive = u.IsActive
            };
        }
       
       public async Task<LibraryResponse> UpdateAsync(UpdateLibraryRequest request)
        {
            var library = await _libraryDBContext.Library.FindAsync(request.LibraryId);
            if (library == null) return null;
            library.LibraryId = request.LibraryId;
            library.BranchName = request.BranchName;
            library.Address = request.Address;
            library.IsActive = request.IsActive;
            

            _libraryDBContext.Library.Update(library);
            await _libraryDBContext.SaveChangesAsync();

            return await GetByIdAsync(library.LibraryId);
        }
    }
}
