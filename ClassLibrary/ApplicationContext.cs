using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary;

public class ApplicationContext : DbContext
{
    public DbSet<Author> Author { get; set; } = null!;
    public DbSet<Publisher> Publisher { get; set; } = null!;
    public DbSet<Genre> Genre { get; set; } = null!;
    public DbSet<User> User { get; set; } = null!;
    public DbSet<Book> Book { get; set; } = null!;
    public DbSet<AddBook> AddBook { get; set; } = null!;
    public DbSet<Statistics> Statistics { get; set; } = null!;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=localhost\MSSQLSERVER01;   
            Database=libraryCW;Trusted_Connection=True;TrustServerCertificate=true;");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AddBook>().HasKey(ab => new { ab.id_user, ab.id_book });
        modelBuilder.Entity<Statistics>().HasNoKey();
        base.OnModelCreating(modelBuilder);
    }
}