using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class GenreRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.Genre.AsNoTracking().Cast<object>().ToList();
    }

    public Genre? GetById(int genreId)
    {
        using var db = new ApplicationContext();
        return db.Genre.AsNoTracking().FirstOrDefault(g => g.id_genre == genreId);
    }

    public bool Exists(string name)
    {
        using var db = new ApplicationContext();
        return db.Genre.Any(g => g.Name == name);
    }

    public void Add(Genre genre)
    {
        using var db = new ApplicationContext();
        db.Database.ExecuteSqlInterpolated(
            $@"EXEC procAddGenre
              @name = {genre.Name},
              @description = {genre.Description}");
    }

    public void Update(Genre genre, string propertyName)
    {
        using var db = new ApplicationContext();
        var entry = db.Attach(genre);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(Genre entity)
    {
        using var db = new ApplicationContext();
        db.Genre.Remove(entity);
        db.SaveChanges();
    }
}
