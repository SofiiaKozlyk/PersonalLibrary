using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class PublisherRepository : IPublisherRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.Publisher.AsNoTracking().Cast<object>().ToList();
    }

    public List<Publisher> GetAllPublishers()
    {
        using var db = new ApplicationContext();
        return db.Publisher.AsNoTracking().OrderBy(p => p.Name).ToList();
    }

    public Publisher? GetById(int id)
    {
        using var db = new ApplicationContext();
        return db.Publisher.AsNoTracking().FirstOrDefault(p => p.id_publisher == id);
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

    public void Delete(Publisher publisher)
    {
        using var db = new ApplicationContext();
        db.Publisher.Remove(publisher);
        db.SaveChanges();
    }
}
