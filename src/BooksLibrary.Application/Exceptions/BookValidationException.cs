namespace BooksLibrary.Application.Exceptions;

public class BookValidationException(string message) : Exception(message);

public static class BookValidationMessages
{
    public const string TitleEmpty = "Title cannot be empty";
    public const string AuthorEmpty = "Author cannot be empty";
    public const string PagesInvalid = "Pages must be greater than zero";
}