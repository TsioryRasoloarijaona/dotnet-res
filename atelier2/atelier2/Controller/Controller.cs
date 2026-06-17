using atelier2.Repository;

namespace atelier2.Controller;

public class Controller
{
    IGenericRepository<Author> _authorRepository = new GenericRepository<Author>();
    public IEnumerable<Author> GetAllAuthors() { return _authorRepository.GetAll(); }
    
    public Author GetAuthorById(object id) { return _authorRepository.GetById(id); }
    
    public void InsertAuthor(Author author) { _authorRepository.Insert(author); }
    public void DeleteAuthor(Author author) { _authorRepository.Delete(author); }
    public void DeleteAuthorById(object id) { _authorRepository.Delete(id); }
    
        
}