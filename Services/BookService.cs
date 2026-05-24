using LibrarySystem.Models;
using LibrarySystem.Repositories;

namespace LibrarySystem.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Book>> GetAllAsync()
        => _repository.GetAllAsync();

    public Task<Book?> GetByIdAsync(Guid id)
        => _repository.GetByIdAsync(id);

    public async Task<Book> CreateAsync(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            throw new ArgumentException("Название книги обязательно.");
        if (string.IsNullOrWhiteSpace(book.ISBN))
            throw new ArgumentException("ISBN обязателен.");

        await _repository.AddAsync(book);
        return book;
    }

    public async Task<bool> UpdateAsync(Guid id, Book book)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        book.Id = id;
        await _repository.UpdateAsync(book);
        return true;
    }

    public Task<bool> DeleteAsync(Guid id)
        => DeleteInternalAsync(id);

    public async Task<bool> ChangeStatusAsync(Guid id, BookStatus status)
    {
        var book = await _repository.GetByIdAsync(id);
        if (book is null) return false;

        book.ChangeStatus(status);
        await _repository.UpdateAsync(book);
        return true;
    }

    public async Task<bool> LendBookAsync(Guid id, string borrowerName)
    {
        var book = await _repository.GetByIdAsync(id);
        if (book is null || book.Status != BookStatus.Available)
            return false;

        book.ChangeStatus(BookStatus.Borrowed);
        book.BorrowedBy = borrowerName;
        await _repository.UpdateAsync(book);
        return true;
    }

    private async Task<bool> DeleteInternalAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}