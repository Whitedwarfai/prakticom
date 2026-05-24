namespace LibrarySystem.Models;

public class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int PublishYear { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.Now;
    public BookStatus Status { get; private set; } = BookStatus.Available;
    public string BorrowedBy { get; set; } = string.Empty;

    public void ChangeStatus(BookStatus newStatus)
    {
        Status = newStatus;
    }
}