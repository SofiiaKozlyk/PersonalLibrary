using System.ComponentModel.DataAnnotations;

namespace ClassLibrary.Entities;

public class Author
{
    [Key]
    public int id_author { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime Birthday { get; set; }
    public string Country { get; set; }
    public Author()
    {
    }
    public Author(string firstName, string lastName, DateTime birthday, string country)
    {
        FirstName = firstName;
        LastName = lastName;
        Birthday = birthday;
        Country = country;
    }
}
