using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class Publisher
    {
        [Key]
        public int id_publisher { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public Publisher()
        {
        }
        public Publisher(string name, string email, string country)
        {
            Name = name;
            Email = email;
            Country = country;
        }
    }
}
