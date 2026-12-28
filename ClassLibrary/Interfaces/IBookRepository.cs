using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IBookRepository
{
    List<object> GetAll();
    List<Book> SearchBooks(string search);
    List<Book> GetMyBooks(int userId, string status);
    List<Book> GetFilteredBooks(int? genreId, int? year, string language, int? authorId, int? publisherId, string sort);
    List<int> GetAvailablePublicationYears();
    List<string> GetAvailableLanguages();
    Book? GetById(int id);
    bool ExistsByName(string name);
    void Add(Book book);
    void Update(Book book, string propertyName);
    void Delete(Book book);
}
