using System.Net;
using LibraryManagementSystem.DBContext;
using LibraryManagementSystem.DTOs.Requests;
using LibraryManagementSystem.DTOs.Response;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Implementations
{
    public class BooksService : IBooks
    {
        private readonly LibraryDBContext _libraryDBContext;

        public BooksService(LibraryDBContext libraryDBContext)
        {
            _libraryDBContext = libraryDBContext;
        }
       public async Task<BooksResponse> CreateAsync(CreateBooksRequest request)
        {

            var book = new Books
            {
                Title = request.Title,
                ISBN = request.ISBN,
                Publisher = request.Publisher,

                PublishedYear = request.PublishedYear,
                Description = request.Description,
                Category = request.Category,
                Price = request.Price,
                Edition = request.Edition,
                IsActive = request.IsActive,
                LibraryId = request.LibraryId,
            };
            _libraryDBContext.Books.Add(book);

            await _libraryDBContext.SaveChangesAsync();

            return await GetByIdAsync(book.BookId);
        }
     
       public async Task<bool> DeleteAsync(int id)
        {
            var book = await _libraryDBContext.Books.FindAsync(id);
            if (book == null) return false;

            _libraryDBContext.Books.Remove(book);
            await _libraryDBContext.SaveChangesAsync();
            return true;
        }
     
       public async Task<IEnumerable<BooksResponse>> GetAllAsync()
        {
            return await _libraryDBContext.Books
                 .Include(u => u.Library)
                 .Select(u => new BooksResponse
                 {
                     BookId = u.BookId,
                     Title = u.Title,
                     ISBN = u.ISBN,
                     Publisher = u.Publisher,
                     PublishedYear=u.PublishedYear,
                     Description = u.Description,
                     Category= u.Category,
                     Price = u.Price,
                     Edition = u.Edition,
                     LibraryId=u.LibraryId,
                     IsActive = u.IsActive
                 })
                 .ToListAsync();
        }
      
       public async Task<BooksResponse> GetByIdAsync(int id)
        {
            var u = await _libraryDBContext.Books
               .Include(u => u.Library)
                 .FirstOrDefaultAsync(x => x.BookId == id);

            if (u == null) return null;

            return new BooksResponse
            {
                BookId = u.BookId,
                Title = u.Title,
                ISBN = u.ISBN,
                Publisher = u.Publisher,
                PublishedYear = u.PublishedYear,
                Description = u.Description,
                Category = u.Category,
                Price = u.Price,
                Edition = u.Edition,
                LibraryId = u.LibraryId,
                IsActive = u.IsActive
            };
        }
 
       public async Task<BooksResponse> UpdateAsync(UpdateBooksRequest request)
        {
            var book = await _libraryDBContext.Books.FindAsync(request.BookId);
            if (book == null) return null;

            book.Title = request.Title;
            book.ISBN= request.ISBN;
            book.Publisher = request.Publisher;
            book.PublishedYear = request.PublishedYear;
            book.Description = request.Description;
            book.Category = request.Category;
            book.Price = request.Price;
            book.Edition = request.Edition;
            book.LibraryId = request.LibraryId;
            book.IsActive = request.IsActive; 

            _libraryDBContext.Books.Update(book);
            await _libraryDBContext.SaveChangesAsync();

            return await GetByIdAsync(book.BookId);
        }
    }
}
