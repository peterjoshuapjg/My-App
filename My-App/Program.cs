using Microsoft.EntityFrameworkCore;
using My_App.Models;

var builder = WebApplication.CreateBuilder(args);

// BookStore is the DbContext (SQLite file: library.db)
builder.Services.AddDbContext<BookStore>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=library.db"));

builder.Services.AddControllers();
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Creates library.db with the Books table and the 6 seed books on first run
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<BookStore>().Database.EnsureCreated();
}

app.UseCors();
app.MapControllers();

// HTTP only, same port the React app expects: http://localhost:8000/api
app.Run("http://localhost:8000");