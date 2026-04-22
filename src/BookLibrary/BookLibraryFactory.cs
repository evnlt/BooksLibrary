using BooksLibrary.Application;
using BooksLibrary.Infrastructure.Xml;

namespace BookLibrary;

public static class BookLibraryFactory
{
    public static BookService CreateWithXml(string path)
    {
        var repo = new XmlBookRepository(path);
        return new BookService(repo);
    }
}