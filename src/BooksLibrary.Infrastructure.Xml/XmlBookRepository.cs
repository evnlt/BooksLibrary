using System.Xml.Serialization;
using BooksLibrary.Application;

namespace BooksLibrary.Infrastructure.Xml;

public class XmlBookRepository : IBookRepository
{
    private readonly string _filePath;
    private readonly XmlSerializer _serializer;

    private List<Book> _cache = [];
    private bool _loaded;
    private readonly object _lock = new();

    public XmlBookRepository(string filePath)
    {
        _filePath = filePath;
        _serializer = new XmlSerializer(typeof(List<Book>));
    }

    public Task<IEnumerable<Book>> GetAll()
    {
        Load();
        return Task.FromResult<IEnumerable<Book>>(_cache);
    }

    public Task Create(Book model)
    {
        Load();

        lock (_lock)
        {
            _cache.Add(model);
            Save();
        }

        return Task.CompletedTask;
    }
    
    #region private
    
    private void Load()
    {
        if (_loaded) return;

        lock (_lock)
        {
            if (_loaded) return;

            if (!File.Exists(_filePath))
            {
                _cache = new List<Book>();
            }
            else
            {
                using var stream = File.OpenRead(_filePath);
                _cache = (List<Book>?)_serializer.Deserialize(stream) ?? [];
            }

            _loaded = true;
        }
    }

    private void Save()
    {
        using var stream = File.Create(_filePath);
        _serializer.Serialize(stream, _cache);
    }
    
    #endregion
}