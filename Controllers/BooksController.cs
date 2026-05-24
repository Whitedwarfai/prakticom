using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    public BooksController(IBookService service)
    {
        _service = service;
    }

    /// <summary>
    /// Получить все книги
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Book>>> GetAll()
    {
        var books = await _service.GetAllAsync();
        return Ok(books);
    }

    /// <summary>
    /// Получить книгу по ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Book>> GetById(Guid id)
    {
        var book = await _service.GetByIdAsync(id);
        if (book is null)
            return NotFound(new { message = "Книга не найдена" });
        
        return Ok(book);
    }

    /// <summary>
    /// Добавить новую книгу
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book book)
    {
        try
        {
            var created = await _service.CreateAsync(book);
            return CreatedAtAction(
                nameof(GetById), 
                new { id = created.Id }, 
                created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Обновить книгу
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Book book)
    {
        var updated = await _service.UpdateAsync(id, book);
        if (!updated)
            return NotFound(new { message = "Книга не найдена" });
        
        return NoContent();
    }

    /// <summary>
    /// Изменить статус книги
    /// </summary>
    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] BookStatus status)
    {
        var changed = await _service.ChangeStatusAsync(id, status);
        if (!changed)
            return NotFound(new { message = "Книга не найдена" });
        
        return NoContent();
    }

    /// <summary>
    /// Выдать книгу читателю
    /// </summary>
    [HttpPost("{id:guid}/lend")]
    public async Task<IActionResult> LendBook(Guid id, [FromBody] string borrowerName)
    {
        var lent = await _service.LendBookAsync(id, borrowerName);
        if (!lent)
            return BadRequest(new { message = "Книга недоступна для выдачи" });
        
        return NoContent();
    }

    /// <summary>
    /// Удалить книгу
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Книга не найдена" });
        
        return NoContent();
    }
}