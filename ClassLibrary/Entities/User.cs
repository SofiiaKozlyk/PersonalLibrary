using System.ComponentModel.DataAnnotations;

namespace ClassLibrary.Entities;

public class User
{
    [Key]
    public int id_user { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public DateTime Birthday { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string Status { get; set; }
    public User()
    {
    }
    public User(string login, string password, string firstName, string lastName, string email, DateTime birthday, DateTime registrationDate, string status)
    {
        Login = login;
        Password = password;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Birthday = birthday;
        RegistrationDate = registrationDate;
        Status = status;
    }
}
