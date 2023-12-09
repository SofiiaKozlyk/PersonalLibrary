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
        private TextBox[] textBoxes;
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
                textBoxes = new TextBox[books.Count];
                string baseDirectory = AppContext.BaseDirectory;
                int i = 0;
                foreach (Book b in books)
                {
                    string fullPath = System.IO.Path.Combine(baseDirectory, "..", "..", "..", "..", b.Image);
                    fullPath = System.IO.Path.GetFullPath(fullPath);
                    CreateImage(fullPath, i, b.Name);
                    /*System.Windows.Controls.Image image = CreateImage(fullPath, i, b.Name);
                    BookCatalogStackPanel.Children.Add(image);*/
                    i++;
                }

            }
        }
        public /*System.Windows.Controls.Image*/ void CreateImage(string url, int i, string text)
        {
            var stackPanel = new StackPanel();
            stackPanel.Name = $"StackPanel{i}";
            stackPanel.Margin = new Thickness(0, 10, 10, 10);
            stackPanel.Orientation = Orientation.Horizontal;
            textBoxes[i] = new TextBox();
            textBoxes[i].Text = text;
            textBoxes[i].MinHeight = 50;
            textBoxes[i].Width = 600;
            textBoxes[i].FontFamily = new FontFamily("Arial");
            textBoxes[i].FontSize = 16;
            textBoxes[i].HorizontalAlignment = HorizontalAlignment.Center;
            textBoxes[i].VerticalAlignment = VerticalAlignment.Center;
            textBoxes[i].TextAlignment = TextAlignment.Center;
            textBoxes[i].Background = new SolidColorBrush(Colors.Transparent);
            textBoxes[i].Foreground = new SolidColorBrush(Colors.White);
            Border border = new Border();
            border.BorderBrush = Brushes.White; // Колір рамки
            border.BorderThickness = new Thickness(2);
            border.Child = stackPanel;
            textBoxes[i].BorderThickness = new Thickness(0);
            border.Margin = new Thickness(0, 0, 0, 10);


            System.Windows.Controls.Image image = new System.Windows.Controls.Image();
            image.Width = 100;
            image.Height = 100;
            //image.Margin = new Thickness(0, 300 * i + i * 10, 0, 10);
            image.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(url));
            stackPanel.Children.Add(image);
            stackPanel.Children.Add(textBoxes[i]);
            BookCatalogStackPanel.Children.Add(border);
            //return image;
        }



    }
}
