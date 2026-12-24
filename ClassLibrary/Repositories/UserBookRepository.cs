using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class UserBookRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.AddBook.AsNoTracking().Cast<object>().ToList();
    }

    public bool IsBookAdded(int userId, int bookId)
    {
        using var db = new ApplicationContext();
        return db.AddBook.Any(ab => ab.id_user == userId && ab.id_book == bookId);
    }

    public void Add(int userId, int bookId, string status)
    {
        using var db = new ApplicationContext();
        var userBook = new AddBook(bookId, userId, status);
        db.AddBook.Add(userBook);
        db.SaveChanges();
    }

    public void UpdateStatus(int userId, int bookId, string status)
    {
        using var db = new ApplicationContext();
        var userBook = db.AddBook.FirstOrDefault(ab => ab.id_user == userId && ab.id_book == bookId);
        if (userBook == null)
            return;

        userBook.Status = status;
        db.SaveChanges();
    }

    public void Delete(object entity)
    {
        using var db = new ApplicationContext();
        db.AddBook.Remove((AddBook)entity);
        db.SaveChanges();
    }
}
