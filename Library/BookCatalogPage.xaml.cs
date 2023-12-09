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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookCatalogPage.xaml
    /// </summary>
    public partial class BookCatalogPage : Page
    {
        public BookCatalogPage()
        {
            InitializeComponent();
            Show();
        }
        private void Show()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var books = db.Book.FromSqlRaw("SELECT * FROM Book").ToList();
                string baseDirectory = AppContext.BaseDirectory;
                int i = 0;
                foreach (Book b in books)
                {
                    string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", b.Image);
                    fullPath = System.IO.Path.GetFullPath(fullPath);
                    System.Windows.Controls.Image image = CreateImage(fullPath, i);
                    BookCatalogStackPanel.Children.Add(image);
                    i++;
                }

            }
        }
        public System.Windows.Controls.Image CreateImage(string url, int i)
        {
            System.Windows.Controls.Image image = new System.Windows.Controls.Image();
            image.Width = 300;
            image.Height = 300;
            //image.Margin = new Thickness(0, 300 * i + i * 10, 0, 10);
            image.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(url));
            return image;
        }



    }
}
