using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class StatisticsRepository : IStatisticsRepository
{
    public List<User?> GetTopUsers()
    {
        using var db = new ApplicationContext();
        var topUsers = db.Statistics
            .FromSqlRaw("EXEC procTopUsers")
            .AsEnumerable()
            .Take(3)
            .ToList();

        var userIds = topUsers.Select(u => u.Id).ToList();
        var users = db.User.AsNoTracking().Where(u => userIds.Contains(u.id_user)).ToList();
        return userIds
            .Select(id => users.FirstOrDefault(u => u.id_user == id))
            .Where(u => u != null)
            .ToList();
    }

    public List<Book?> GetTopBooks()
    {
        using var db = new ApplicationContext();
        var topBooks = db.Statistics
            .FromSqlRaw("EXEC procTopBook")
            .AsEnumerable()
            .Take(3)
            .ToList();

        var bookIds = topBooks.Select(b => b.Id).ToList();
        var books = db.Book.AsNoTracking().Where(b => bookIds.Contains(b.id_book)).ToList();
        return bookIds
            .Select(id => books.FirstOrDefault(b => b.id_book == id))
            .Where(b => b != null)
            .ToList();
    }
}
