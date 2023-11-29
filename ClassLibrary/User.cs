using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class User
    {
        [Key]
        public int id_user { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthday { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; }
        public User()
        {
        }
        public User(string login, string password, string firstName, string lastName, DateTime birthday, DateTime registrationDate, string status)
        {
            Login = login;
            Password = password;
            FirstName = firstName;
            LastName = lastName;
            Birthday = birthday;
            RegistrationDate = registrationDate;
            Status = status;
        }
    }
}
