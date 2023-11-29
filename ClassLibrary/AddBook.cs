using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary
{
    public class AddBook
    {
        public int id_book { get; set; }
        public int id_user { get; set; }
        public string Status { get; set; }
        public AddBook()
        {

        }
        public AddBook(int id_book, int id_user, string status)
        {
            this.id_book = id_book;
            this.id_user = id_user;
            Status = status;
        }
    }
}
