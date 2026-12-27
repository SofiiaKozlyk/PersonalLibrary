using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly IDbContextFactory<ApplicationContext> _contextFactory;

    public GenreRepository(IDbContextFactory<ApplicationContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<object> GetAll()
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Genre.AsNoTracking().Cast<object>().ToList();
    }

    public List<Genre> GetAllGenres()
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Genre.AsNoTracking().OrderBy(g => g.Name).ToList();
    }

    public Genre? GetById(int id)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Genre.AsNoTracking().FirstOrDefault(g => g.id_genre == id);
    }

    public bool Exists(string name)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.Genre.Any(g => g.Name == name);
    }

    public void Add(Genre genre)
    {
        using var db = _contextFactory.CreateDbContext();
        db.Database.ExecuteSqlInterpolated(
            $@"EXEC procAddGenre
              @name = {genre.Name},
              @description = {genre.Description}");
    }

    public void Update(Genre genre, string propertyName)
    {
        using var db = _contextFactory.CreateDbContext();
        var entry = db.Attach(genre);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(Genre genre)
    {
        using var db = _contextFactory.CreateDbContext();
        db.Genre.Remove(genre);
        db.SaveChanges();
    }
}
