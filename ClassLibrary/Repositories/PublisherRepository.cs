using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class PublisherRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.Publisher.AsNoTracking().Cast<object>().ToList();
    }

    public Publisher? GetById(int publisherId)
    {
        using var db = new ApplicationContext();
        return db.Publisher.AsNoTracking().FirstOrDefault(p => p.id_publisher == publisherId);
    }

    public bool ExistsByNameOrEmail(string name, string email)
    {
        using var db = new ApplicationContext();
        return db.Publisher.Any(p =>
            p.Name == name ||
            p.Email == email);
    }

    public void Add(Publisher publisher)
    {
        using var db = new ApplicationContext();
        db.Database.ExecuteSqlInterpolated(
            $@"EXEC procAddPublisher
              @name = {publisher.Name},
              @email = {publisher.Email},
              @country = {publisher.Country}");
    }

    public void Update(Publisher publisher, string propertyName)
    {
        using var db = new ApplicationContext();
        var entry = db.Attach(publisher);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(Publisher entity)
    {
        using var db = new ApplicationContext();
        db.Publisher.Remove(entity);
        db.SaveChanges();
    }
}
