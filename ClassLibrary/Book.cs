using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class Book
    {
        [Key]
        public int id_book { get; set; }
        public string Image { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int PublicationYear { get; set; }
        public int id_genre { get; set; }
        public int id_publisher { get; set; }
        public int id_author { get; set; }
        public Book()
        {
        }
        public Book(string image, string name, string description, string language, int publicationYear, int id_genre, int id_publisher, int id_author)
        {
            Image = image;
            Name = name;
            Description = description;
            Language = language;
            PublicationYear = publicationYear;
            this.id_genre = id_genre;
            this.id_publisher = id_publisher;
            this.id_author = id_author;
        }
    }
}
