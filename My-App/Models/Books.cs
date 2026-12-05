namespace My_App.Models
{
    public class Books
    {
      public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string genre { get; set; }
        public Boolean isBorrowed { get; set; }
        public string borrowerName { get; set; }
    }
}
