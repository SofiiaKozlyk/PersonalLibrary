using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class BookRepository : IBookRepository
{
    private readonly IDbContextFactory<ApplicationContext> _contextFactory;

    public BookRepository(IDbContextFactory<ApplicationContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<object> GetAll()
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book.AsNoTracking().Cast<object>().ToList();
    }

    public List<Book> SearchBooks(string search)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book
            .AsNoTracking()
            .Where(b =>
                EF.Functions.Like(b.Name, $"%{search}%") ||
                EF.Functions.Like(b.Description, $"%{search}%") ||
                EF.Functions.Like(b.Author.FirstName, $"%{search}%") ||
                EF.Functions.Like(b.Author.LastName, $"%{search}%") ||
                EF.Functions.Like(b.Genre.Name, $"%{search}%"))
            .ToList();
    }

    public List<Book> GetMyBooks(int userId, string status)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book
            .AsNoTracking()
            .Where(b => db.AddBook.Any(ab =>
                ab.id_book == b.id_book &&
                ab.id_user == userId &&
                (status == "Усі" || ab.Status == status)))
            .ToList();
    }

    public List<Book> GetFilteredBooks(int? genreId, int? year, string language, int? authorId, int? publisherId, string sort)
    {
        using var db = _contextFactory.CreateDbContext();
        var query = db.Book.AsNoTracking().AsQueryable();
        if (genreId.HasValue)
            query = query.Where(b => b.id_genre == genreId.Value);

        if (year.HasValue)
            query = query.Where(b => b.PublicationYear == year.Value);

        if (!string.IsNullOrWhiteSpace(language))
            query = query.Where(b => b.Language == language);

        if (authorId.HasValue)
            query = query.Where(b => b.id_author == authorId.Value);

        if (publisherId.HasValue)
            query = query.Where(b => b.id_publisher == publisherId.Value);

        query = sort == "Від А до Я"
            ? query.OrderBy(b => b.Name)
            : query.OrderByDescending(b => b.Name);

        return query.ToList();
    }

    public List<int> GetAvailablePublicationYears()
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book.AsNoTracking().Select(b => b.PublicationYear).Distinct().OrderBy(y => y).ToList();
    }

    public List<string> GetAvailableLanguages()
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book.AsNoTracking().Select(b => b.Language).Distinct().OrderBy(l => l).ToList();
    }

    public Book? GetById(int id)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book.AsNoTracking().FirstOrDefault(b => b.id_book == id);
    }

    public bool ExistsByName(string name)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Book.Any(b => b.Name == name);
    }

    public void Add(Book book)
    {
        using var db = _contextFactory.CreateDbContext();
        db.Database.ExecuteSqlInterpolated($@"
        EXEC procAddBook
            @image = {book.Image},
            @name = {book.Name},
            @description = {book.Description},
            @language = {book.Language},
            @publicationYear = {book.PublicationYear},
            @idGenre = {book.id_genre},
            @idPublisher = {book.id_publisher},
            @idAuthor = {book.id_author}");
    }

    public void Update(Book book, string propertyName)
    {
        using var db = _contextFactory.CreateDbContext();
        var entry = db.Attach(book);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(Book book)
    {
        using var db = _contextFactory.CreateDbContext();
        db.Book.Remove(book);
        db.SaveChanges();
    }
}
