using ClassLibrary.Entities;
using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace Library.Models;

public class BookCatalogItem
{
    public Book Book { get; }

    public string Name => Book.Name;

    public BitmapImage? Image { get; }

    public BookCatalogItem(Book book)
    {
        Book = book;
        string baseDirectory = AppContext.BaseDirectory;
        string fullPath = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "..", book.Image));
        if (File.Exists(fullPath))
            Image = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
    }
}
