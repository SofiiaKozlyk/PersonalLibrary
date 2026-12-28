using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbContextFactory<ApplicationContext> _contextFactory;

    public UserRepository(IDbContextFactory<ApplicationContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public List<object> GetAll()
    {
        using var db = _contextFactory.CreateDbContext();
        return db.User.AsNoTracking().Cast<object>().ToList();
    }

    public bool ExistsByLoginOrEmail(string login, string email)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.User.Any(u => u.Login == login || u.Email == email);
    }

    public User? GetByLogin(string login)
    {
        using var db = _contextFactory.CreateDbContext();
        return db.User.FirstOrDefault(u => u.Login == login);
    }

    public void Add(User user)
    {
        using var db = _contextFactory.CreateDbContext();
        db.Database.ExecuteSqlInterpolated(
                    $@"EXEC procAddUser
                        @login = {user.Login},
                        @password = {user.Password},
                        @firstName = {user.FirstName},
                        @lastName = {user.LastName},
                        @email = {user.Email},
                        @birthday = {user.Birthday},
                        @registrationDate = {user.RegistrationDate}");

    }

    public void Update(User user)
    {
        using var db = _contextFactory.CreateDbContext();
        db.User.Update(user);
        db.SaveChanges();
    }

    public void Update(User user, string propertyName)
    {
        using var db = _contextFactory.CreateDbContext();
        var entry = db.Attach(user);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(User user)
    {
        using var db = _contextFactory.CreateDbContext();
        db.User.Remove(user);
        db.SaveChanges();
    }
}
