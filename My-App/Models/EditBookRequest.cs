namespace My_App.Models;

// PUT /api/books/{id}
public class EditBookRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? Genre { get; set; }
}