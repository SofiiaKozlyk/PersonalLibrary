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
}
