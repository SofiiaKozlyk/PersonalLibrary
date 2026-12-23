using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class PublisherRepository
{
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
}
