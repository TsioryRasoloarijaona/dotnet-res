using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace codex_first_tp.Entity;

public class Operation
{
    [Key]
    public int Id { get; set; }

    public DateTime DateOperation { get; set; }

    // Foreign key
    public Guid MedecinId { get; set; }

    [ForeignKey("MedecinId")]
    public virtual Medecin Medecin { get; set; }
}