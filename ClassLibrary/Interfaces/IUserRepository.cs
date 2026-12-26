using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IUserRepository
{
    List<object> GetAll();
    bool ExistsByLoginOrEmail(string login, string email);
    User? GetByLogin(string login);
    void Add(User user);
    void Update(User user);
    void Update(User user, string propertyName);
    void Delete(User user);
}
