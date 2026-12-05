using Microsoft.EntityFrameworkCore;

public class Rusu_Sorin_Lab2Context(DbContextOptions<Rusu_Sorin_Lab2Context> options) : DbContext(options)
{
    public DbSet<Rusu_Sorin_Lab2.Models.Book> Book { get; set; } = default!;

    public DbSet<Rusu_Sorin_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Rusu_Sorin_Lab2.Models.Author> Author { get; set; } = default!;
    public DbSet<Rusu_Sorin_Lab2.Models.Category> Category { get; set; } = default!;
}