namespace BooksLibrary.Application;

public class BookService // TODO - add interface if necessary  
{
    private readonly IBookRepository _bookRepository;
    private readonly BookValidator _bookValidator;

    public BookService(IBookRepository bookRepository, BookValidator bookValidator)
    {
        _bookRepository = bookRepository;
        _bookValidator = bookValidator;
    }

    public async Task Add(Book book)
    {
        _bookValidator.Validate(book);
        await _bookRepository.Create(book);
    }

    public async Task<IEnumerable<Book>> GetAll()
    {
        var result = await _bookRepository.GetAll();

        return result
            .OrderBy(b => b.Author)
            .ThenBy(b => b.Title);
    }

    public async Task<IEnumerable<Book>> Search(string keyword)
    {
        var books = await _bookRepository.GetAll();

        return books.Where(b =>
            b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }
}