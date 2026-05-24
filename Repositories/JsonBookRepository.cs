using System.Text.Json;
using System.Text.Json.Serialization;
using LibrarySystem.Models;

namespace LibrarySystem.Repositories;

public class JsonBookRepository : IBookRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonBookRepository(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return new List<Book>();

        var json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Book>();

        return JsonSerializer.Deserialize<List<Book>>(json, _options) 
            ?? new List<Book>();
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        var books = await GetAllAsync();
        return books.FirstOrDefault(b => b.Id == id);
    }

    public async Task AddAsync(Book book)
    {
        var books = await GetAllAsync();
        books.Add(book);
        await SaveAllAsync(books);
    }

    public async Task UpdateAsync(Book book)
    {
        var books = await GetAllAsync();
        var index = books.FindIndex(b => b.Id == book.Id);
        if (index >= 0)
        {
            books[index] = book;
            await SaveAllAsync(books);
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var books = await GetAllAsync();
        books.RemoveAll(b => b.Id == id);
        await SaveAllAsync(books);
    }

    private async Task SaveAllAsync(List<Book> books)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(books, _options);
        await File.WriteAllTextAsync(_filePath, json);
    }
}