
using System.Data.Entity;
using BookTracker.Models;

namespace BookTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base(@"Server=.\SQLEXPRESS;Database=BookTracker;Trusted_Connection=True;")
        {
        }

        public DbSet<Book> Books { get; set; }
    }
}
