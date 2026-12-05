
namespace My_App.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string Genre { get; set; } = "";
        public bool IsBorrowed { get; set; }
        public string? BorrowerName { get; set; }
    }
}
