using Microsoft.EntityFrameworkCore;

namespace My_App.Models;

// BookStore IS the DbContext. The books are stored inside it (SQLite) and seeded on first run.

public class BookStore : DbContext

{

    public BookStore(DbContextOptions<BookStore> options) : base(options) { }

    public DbSet<Book> Books => Set<Book>();

    // The 6 starting books.

    private static readonly Book[] SeedBooks =

    {

        new() { Id = 1, Title = "Clean Code",               Author = "Robert C. Martin",  genre = "Tech",        isBorrowed = false, borrowerName = null },

        new() { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt",       genre = "Tech",        isBorrowed = true,  borrowerName = "Juan" },

        new() { Id = 3, Title = "Dune",                     Author = "Frank Herbert",     genre = "Sci-Fi",      isBorrowed = false, borrowerName = null },

        new() { Id = 4, Title = "Sapiens",                  Author = "Yuval Noah Harari", genre = "Non-Fiction", isBorrowed = false, borrowerName = null },

        new() { Id = 5, Title = "The Hobbit",               Author = "J.R.R. Tolkien",    genre = "Fiction",     isBorrowed = false, borrowerName = null },

        new() { Id = 6, Title = "A People's History of the United States", Author = "Howard Zinn", genre = "History", isBorrowed = false, borrowerName = null },

    };

    protected override void OnModelCreating(ModelBuilder modelBuilder)

    {

        modelBuilder.Entity<Book>(e =>

        {

            e.HasKey(b => b.Id);

            e.Property(b => b.Title).IsRequired().HasMaxLength(200);

            e.Property(b => b.Author).IsRequired().HasMaxLength(200);

            e.Property(b => b.genre).HasMaxLength(50);

            e.Property(b => b.borrowerName).HasMaxLength(100);

            e.HasData(SeedBooks);

        });

    }

}
