using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class AuthorRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.Author.AsNoTracking().Cast<object>().ToList();
    }

    public Author? GetById(int authorId)
    {
        using var db = new ApplicationContext();
        return db.Author.AsNoTracking().FirstOrDefault(a => a.id_author == authorId);
    }

    public bool Exists(string firstName, string lastName)
    {
        using var db = new ApplicationContext();
        return db.Author.Any(a =>
            a.FirstName == firstName &&
            a.LastName == lastName);
    }

    public void Add(Author author)
    {
        using var db = new ApplicationContext();
        db.Database.ExecuteSqlInterpolated(
            $@"EXEC procAddAuthor 
              @firstName = {author.FirstName},
              @lastName = {author.LastName},
              @birthday = {author.Birthday},
              @country = {author.Country}");
    }

    public void Update(Author author, string propertyName)
    {
        using var db = new ApplicationContext();
        var entry = db.Attach(author);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(Author entity)
    {
        using var db = new ApplicationContext();
        db.Author.Remove(entity);
        db.SaveChanges();
    }
}
