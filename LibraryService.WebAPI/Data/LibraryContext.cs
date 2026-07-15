using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Data;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<Library> Libraries { get; set; } = null!;

    public DbSet<Book> Books { get; set; } = null!;
}

public class Book
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Category { get; set; }

    public int LibraryId { get; set; }

    public virtual Library Library { get; set; } = null!;
}

public class Library
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Location { get; set; } = null!;
}
