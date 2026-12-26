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
        optionsBuilder.UseSqlServer(@"Server=localhost\SQLEXPRESS;   
            Database=libraryCW;Trusted_Connection=True;TrustServerCertificate=true;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AddBook>().HasKey(ab => new { ab.id_user, ab.id_book });
        modelBuilder.Entity<Statistics>().HasNoKey();

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany()
            .HasForeignKey(b => b.id_author);

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Genre)
            .WithMany()
            .HasForeignKey(b => b.id_genre);

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Publisher)
            .WithMany()
            .HasForeignKey(b => b.id_publisher);

        base.OnModelCreating(modelBuilder);
    }
}