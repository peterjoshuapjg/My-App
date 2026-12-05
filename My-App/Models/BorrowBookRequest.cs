namespace My_App.Models;

// PATCH /api/books/{id}/borrow
public class BorrowBookRequest
{
    public string? BorrowerName { get; set; }
}