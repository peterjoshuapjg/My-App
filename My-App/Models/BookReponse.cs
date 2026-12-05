namespace My_App.Models;

// Returned by GET, POST, PUT and the borrow/return PATCH endpoints.

// JSON: id, title, author, genre, isBorrowed, borrowerName

public class BookResponse

{

    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Author { get; set; } = "";

    public string Genre { get; set; } = "";

    public bool IsBorrowed { get; set; }

    public string? BorrowerName { get; set; }

    public static BookResponse From(Book b) => new()

    {

        Id = b.Id,

        Title = b.Title,

        Author = b.Author,

        Genre = b.genre,

        IsBorrowed = b.isBorrowed,

        BorrowerName = b.borrowerName

    };

}
