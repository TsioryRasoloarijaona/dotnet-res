using System.Data.Entity;

namespace codex_first_tp.Entity;

public class ClinicContext : DbContext
{
    public ClinicContext() : base("name=clinicMapping")
    {
    }

    public DbSet<Medecin> Medecins { get; set; }
    public DbSet<Operation> Operations { get; set; }
}