using System.ComponentModel.DataAnnotations;

namespace ClassLibrary.Entities;

public class Genre
{
    [Key]
    public int id_genre { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public Genre()
    {
    }
    public Genre(string name, string description)
    {
        Name = name;
        Description = description;
    }
}
