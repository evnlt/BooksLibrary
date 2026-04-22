using BooksLibrary.Application.Exceptions;

namespace BooksLibrary.Application;

public class BookValidator
{
    public void Validate(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
        {
            throw new BookValidationException(BookValidationMessages.TitleEmpty);
        }
        
        if (string.IsNullOrWhiteSpace(book.Author))
        {
            throw new BookValidationException(BookValidationMessages.AuthorEmpty);
        }
        
        if (book.Pages <= 0)
        {
            throw new BookValidationException(BookValidationMessages.PagesInvalid);
        }
    }
}