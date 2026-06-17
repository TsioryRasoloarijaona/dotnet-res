using atelier1.Models;

internal class Program
{
    static void Main(string[] args)
    {
        BiblioContext db = new BiblioContext();
        //db.Authors.Add(new Author { Name = "vinci", FirstName = "leonardo" });
        //db.SaveChanges();
        db.Books.Add(new Book { Title = "le code da vinci", AuthorId = 2 });
        db.Books.Add(new Book { Title = "victor hugo book" , AuthorId = 1 });
        db.SaveChanges();
        db.Authors.ToList().ForEach(a => 
           Console.WriteLine($"{a.FirstName} | {a.Name} | {a.Id}"));
        
    }
}