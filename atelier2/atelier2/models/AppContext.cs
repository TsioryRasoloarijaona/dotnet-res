using Microsoft.EntityFrameworkCore;

namespace atelier2;

public class AppContext : DbContext
{
    public DbSet<Author> authors { get; set; }
    public DbSet<Book> books { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Database=biblio_code;Username=postgres;Password=postgres");
    }
}