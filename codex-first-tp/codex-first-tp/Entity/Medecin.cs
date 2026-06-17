using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.VisualBasic.CompilerServices;

namespace codex_first_tp.Entity;
[Table("Medecins")]
public class Medecin
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(5)]
    public string Titre { get; set; }

    [Required]
    [MaxLength(30)]
    public string Nom { get; set; }

    [Required]
    [MaxLength(30)]
    public string Prenom { get; set; }
    
    public virtual ICollection<Operation> Operations { get; set; }
}