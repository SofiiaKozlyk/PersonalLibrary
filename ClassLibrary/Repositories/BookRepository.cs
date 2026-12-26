using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class BookRepository : IBookRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.Book.AsNoTracking().Cast<object>().ToList();
    }

    public List<Book> SearchBooks(string search)
    {
        using var db = new ApplicationContext();
        string pattern = $"%{search}%";
        return db.Book
            .FromSqlInterpolated($@"
                SELECT Book.* FROM Book 
                INNER JOIN Genre ON Genre.id_genre = Book.id_genre 
                INNER JOIN Author ON Author.id_author = Book.id_author 
                INNER JOIN Publisher ON Publisher.id_publisher = Book.id_publisher 
                WHERE Book.Name LIKE {pattern} 
                   OR Book.Description LIKE {pattern} 
                   OR Author.FirstName LIKE {pattern} 
                   OR Author.LastName LIKE {pattern} 
                   OR Genre.Name LIKE {pattern}")
            .AsNoTracking()
            .ToList();
    }

    public List<Book> GetMyBooks(int userId, string status)
    {
        using var db = new ApplicationContext();
        if (status == "Усі")
        {
            return db.Book
                .FromSqlInterpolated($@"
                    SELECT Book.* FROM Book 
                    INNER JOIN AddBook ON AddBook.id_book = Book.id_book 
                    WHERE AddBook.id_user = {userId}")
                .AsNoTracking()
                .ToList();
        }

        return db.Book
            .FromSqlInterpolated($@"
                SELECT Book.* FROM Book 
                INNER JOIN AddBook ON AddBook.id_book = Book.id_book 
                WHERE AddBook.id_user = {userId} 
                AND AddBook.Status = {status}")
            .AsNoTracking()
            .ToList();
    }
    public List<Book> GetFilteredBooks(int? genreId, int? year, string language, int? authorId, int? publisherId, string sort)
    {
        using var db = new ApplicationContext();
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
    public Book? GetById(int id)
    {
        using var db = new ApplicationContext();
        return db.Book.AsNoTracking().FirstOrDefault(b => b.id_book == id);
    }

    public bool ExistsByName(string name)
    {
        using var db = new ApplicationContext();
        return db.Book.Any(b => b.Name == name);
    }

    public void Add(Book book)
    {
        using var db = new ApplicationContext();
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
        using var db = new ApplicationContext();
        var entry = db.Attach(book);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(Book book)
    {
        using var db = new ApplicationContext();
        db.Book.Remove(book);
        db.SaveChanges();
    }
}
