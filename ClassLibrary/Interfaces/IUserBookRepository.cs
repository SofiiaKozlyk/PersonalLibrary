using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IUserBookRepository
{
    List<object> GetAll();
    bool IsBookAdded(int userId, int bookId);
    string? GetBookStatus(int userId, int bookId);
    void Add(int userId, int bookId, string status);
    void UpdateStatus(int userId, int bookId, string status);
    void Update(AddBook userBook, string propertyName);
    void Delete(AddBook userBook);
}
