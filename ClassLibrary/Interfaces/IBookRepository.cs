using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IBookRepository
{
    List<object> GetAll();
    List<Book> SearchBooks(string search);
    List<Book> GetMyBooks(int userId, string status);
    List<Book> GetFilteredBooks(int? genreId, int? year, string language, int? authorId, int? publisherId, string sort);
    Book? GetById(int id);
    void Update(Book book, string propertyName);
    void Delete(Book book);
}
