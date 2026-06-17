using System.ComponentModel.DataAnnotations;

namespace atelier2;

public class Author
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string FirstName { get; set; }
    public string Name { get; set; }
    public List<Book> Books { get; set; }
    
}