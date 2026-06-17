// See https://aka.ms/new-console-template for more information

using System.Security.Cryptography.X509Certificates;
using atelier2;
using atelier2.Repository;
using Microsoft.EntityFrameworkCore;
using AppContext = atelier2.AppContext;

internal class Program

{
    
    static void Main(string[] args)
    {
        IGenericRepository<Author> authorRepository = new GenericRepository<Author>();
        IGenericRepository<Book> bookRepository = new GenericRepository<Book>();

        IEnumerable<Author> authors = authorRepository.GetAll();
        IEnumerable<Book> books = bookRepository.GetAll();

        foreach (Author author in authors)
        {
            Console.WriteLine(author.FirstName + " " + author.Name);
        }

    }
}