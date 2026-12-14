using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class GenreRepository
{
    public Genre? GetById(int genreId)
    {
        using var db = new ApplicationContext();
        return db.Genre.AsNoTracking().FirstOrDefault(g => g.id_genre == genreId);
    }
}
