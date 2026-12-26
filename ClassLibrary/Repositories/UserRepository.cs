using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary.Repositories;

public class UserRepository : IUserRepository
{
    public List<object> GetAll()
    {
        using var db = new ApplicationContext();
        return db.User.AsNoTracking().Cast<object>().ToList();
    }

    public bool ExistsByLoginOrEmail(string login, string email)
    {
        using var db = new ApplicationContext();
        return db.User.Any(u => u.Login == login || u.Email == email);
    }

    public User? GetByLogin(string login)
    {
        using var db = new ApplicationContext();
        return db.User.FirstOrDefault(u => u.Login == login);
    }

    public void Add(User user)
    {
        using var db = new ApplicationContext();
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
        using var db = new ApplicationContext();
        db.User.Update(user);
        db.SaveChanges();
    }

    public void Update(User user, string propertyName)
    {
        using var db = new ApplicationContext();
        var entry = db.Attach(user);
        entry.Property(propertyName).IsModified = true;
        db.SaveChanges();
    }

    public void Delete(User user)
    {
        using var db = new ApplicationContext();
        db.User.Remove(user);
        db.SaveChanges();
    }
}
