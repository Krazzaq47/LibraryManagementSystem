using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.DBContext
{
    public class LibraryDBContext : DbContext
    {
        public LibraryDBContext(DbContextOptions<LibraryDBContext> options)
          : base(options) { }
        public DbSet<Library> Library {  get; set; }
        public DbSet<Members> Members { get; set; }
        public DbSet<Books> Books { get; set; }
       
    }
}
