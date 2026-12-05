namespace My_App.Models
{
    public class BookResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public bool IsBorrowed { get; set; }
        public string BorrowerName { get; set; }

        public BookResponse from(Books b) => new()
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Genre = b.genre,
            IsBorrowed = b.isBorrowed,
            BorrowerName = b.borrowerName
        };
    }
}
