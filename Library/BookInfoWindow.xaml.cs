using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookInfoWindow.xaml
    /// </summary>
    public partial class BookInfoWindow : Window
    {
        public BookInfoWindow(Book book)
        {
            InitializeComponent();
            BookName.Text = book.Name;
            //BookAuthor.Text = book.Author;
            BookDescription.Text = book.Description;
            BookPublicationYear.Text = $"{book.PublicationYear}";

        }
    }
}
