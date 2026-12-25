using ClassLibrary.Entities;

namespace ClassLibrary.Interfaces;

public interface IPublisherRepository
{
    List<object> GetAll();
    Publisher? GetById(int id);
    bool ExistsByNameOrEmail(string name, string email);
    void Add(Publisher publisher);
    void Update(Publisher publisher, string propertyName);
    void Delete(Publisher publisher);
}
