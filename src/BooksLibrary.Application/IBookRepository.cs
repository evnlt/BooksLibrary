namespace BooksLibrary.Application;

public interface IBookRepository
{
    // TODO - should return a paginated collection, and take pagination as a parameter
    // TODO - add filter class parameter
    Task<IEnumerable<Book>> GetAll();
    Task Create(Book model);
}