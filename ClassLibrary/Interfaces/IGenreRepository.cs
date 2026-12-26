using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IGenreRepository
{
    List<object> GetAll();
    List<Genre> GetAllGenres();
    Genre? GetById(int id);
    bool Exists(string name);
    void Add(Genre genre);
    void Update(Genre genre, string propertyName);
    void Delete(Genre genre);
}
