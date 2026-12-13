using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class BookRepository
{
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
}
