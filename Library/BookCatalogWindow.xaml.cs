using ClassLibrary;
using Microsoft.EntityFrameworkCore;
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
using static System.Net.Mime.MediaTypeNames;
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookCatalogWindow.xaml
    /// </summary>
    public partial class BookCatalogWindow : Window
    {
        public BookCatalogWindow()
        {
            InitializeComponent();
            BookCatalogFrame.Content = new BookCatalogPage();
        }
       /* private void Show()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var books = db.Book.FromSqlRaw("SELECT * FROM Book").ToList();
                string baseDirectory = AppContext.BaseDirectory;
                foreach (Book b in books)
                {
                    string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", b.Image);
                    fullPath = System.IO.Path.GetFullPath(fullPath);
                    System.Windows.Controls.Image image = CreateImage(fullPath);
                    BookGrid.Children.Add(image);
                }

            }
        }*/

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Show();
        }

        /*public System.Windows.Controls.Image CreateImage(string url)
        {
            System.Windows.Controls.Image image = new System.Windows.Controls.Image();
            image.Width = 300;
            image.Height = 300;
            image.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(url));
            return image;
        }*/
    }
}
