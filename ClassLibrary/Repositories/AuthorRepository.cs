using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class AuthorRepository
{
    public Author? GetById(int authorId)
    {
        using var db = new ApplicationContext();
        return db.Author.AsNoTracking().FirstOrDefault(a => a.id_author == authorId);
    }
}
