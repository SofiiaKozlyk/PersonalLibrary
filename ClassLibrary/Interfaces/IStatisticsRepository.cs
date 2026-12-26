using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IStatisticsRepository
{
    List<User?> GetTopUsers();
    List<Book?> GetTopBooks();
}
