using System.Data.Entity;

namespace webapp.Models;

public class DataEntities : DbContext
{
    public DataEntities(string connectionString) : base(connectionString)
    {
    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Owner> Owners { get; set; }
    public DbSet<PortfolioItem> PortFolioItems { get; set; }
}