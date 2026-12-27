using ClassLibrary.Entities;
using System.Windows;

namespace Library.Models;

public class BookCatalogPageParameters
{
    public string SortItem { get; set; }
    public int? GenreId { get; set; }
    public int? Year { get; set; }
    public string Language { get; set; }
    public int? AuthorId { get; set; }
    public int? PublisherId { get; set; }
    public Window Window { get; set; }
    public User User { get; set; }
}
