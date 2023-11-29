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
        public string Name { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int PublicationYear { get; set; }
        public int id_genre { get; set; }
        public int id_publiser { get; set; }
        public int id_author { get; set; }
        public Book()
        {
        }
        public Book(string name, string description, string language, int publicationYear, int id_genre, int id_publiser, int id_author)
        {
            Name = name;
            Description = description;
            Language = language;
            PublicationYear = publicationYear;
            this.id_genre = id_genre;
            this.id_publiser = id_publiser;
            this.id_author = id_author;
        }
    }
}
