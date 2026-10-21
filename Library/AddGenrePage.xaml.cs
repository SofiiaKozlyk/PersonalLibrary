using ClassLibrary;
using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class AddGenrePage : Page
{
    public AddGenrePage()
    {
        InitializeComponent();
    }
    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        using (ApplicationContext db = new ApplicationContext())
        {
            List<Genre> genreList = new List<Genre>();
            genreList = db.Genre.FromSqlRaw($"SELECT * FROM Genre WHERE Name = \'{NameText.Text}\'").ToList();
            if (string.IsNullOrEmpty(NameText.Text) ||
                string.IsNullOrEmpty(DescriptionText.Text))
            {
                MessageBox.Show("Заповніть усі поля!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if (genreList.Count > 0)
            {
                MessageBox.Show("Такий жанр вже існує!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                db.Database.ExecuteSqlRaw($"EXEC procAddGenre @name = \'{NameText.Text}\', @description = \'{DescriptionText.Text}\'");
            }
        }
    }
}
