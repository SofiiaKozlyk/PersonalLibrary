using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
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
}
