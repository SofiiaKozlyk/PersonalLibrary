using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IAuthorRepository
{
    List<object> GetAll();
    List<Author> GetAllAuthors();
    Author? GetById(int id);
    bool Exists(string firstName, string lastName);
    void Add(Author author);
    void Update(Author author, string propertyName);
    void Delete(Author author);
}
