using ClassLibrary;
using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Library;

public partial class BookCatalogWindow : Window
{
    private ComboBoxItem sortSelectedItem;
    private ComboBoxItem genresSelectedItem;
    private ComboBoxItem booksYearSelectedItem;
    private ComboBoxItem booksLanguageSelectedItem;
    private ComboBoxItem authorsSelectedItem;
    private ComboBoxItem publishersSelectedItem;
    WrapPanel wrapPanel;
    public ComboBox genresComboBox;
    public ComboBox booksYearComboBox;
    public ComboBox booksLanguageComboBox;
    public ComboBox authorsComboBox;
    public ComboBox publishersComboBox;
    private User User;
    public BookCatalogWindow(User user)
    {
        InitializeComponent();
        AddFilter();
        SortComboBox.SelectedIndex = 0;
        sortSelectedItem = (ComboBoxItem)SortComboBox.Items[SortComboBox.SelectedIndex];
        genresSelectedItem = (ComboBoxItem)genresComboBox.Items[genresComboBox.SelectedIndex];
        booksYearSelectedItem = (ComboBoxItem)booksYearComboBox.Items[booksYearComboBox.SelectedIndex];
        booksLanguageSelectedItem = (ComboBoxItem)booksLanguageComboBox.Items[booksLanguageComboBox.SelectedIndex];
        authorsSelectedItem = (ComboBoxItem)authorsComboBox.Items[authorsComboBox.SelectedIndex];
        publishersSelectedItem = (ComboBoxItem)publishersComboBox.Items[publishersComboBox.SelectedIndex];
        User = user;
        BookCatalogFrame.Content = new BookCatalogPage(sortSelectedItem.Content.ToString(), genresSelectedItem.Content.ToString(), booksYearSelectedItem.Content.ToString(), booksLanguageSelectedItem.Content.ToString(), authorsSelectedItem.Content.ToString(), publishersSelectedItem.Content.ToString(), this, User);
        User = user;
        if (User.Status.Trim() != "Admin")
        {
            ComboBoxItem windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[3];
            windowSelectedItem.IsEnabled = false;
        }
    }
    private void AddFilter()
    {
        using (ApplicationContext db = new ApplicationContext())
        {
            var genres = db.Genre.AsNoTracking().OrderBy(g => g.Name).ToList();
            var booksYear = db.Book.Select(b => b.PublicationYear).Distinct().OrderBy(y => y).ToList();
            var booksLanguage = db.Book.Select(b => b.Language).Distinct().OrderBy(l => l).ToList();
            var authors = db.Author.AsNoTracking().OrderBy(a => a.LastName).ThenBy(a => a.FirstName).ToList();
            var publishers = db.Publisher.AsNoTracking().OrderBy(p => p.Name).ToList();

            wrapPanel = new WrapPanel
            {
                Orientation = Orientation.Horizontal,
                Height = 250,
                Width = 700,
                Background = new SolidColorBrush(Colors.White),
                VerticalAlignment = VerticalAlignment.Top
            };
            Grid.SetRow(wrapPanel, 1);

            var genresLabel = new Label
            {
                Content = "Жанр: ",
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            wrapPanel.Children.Add(genresLabel);

            var booksYearLabel = new Label
            {
                Content = "Рік публікації: ",
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            wrapPanel.Children.Add(booksYearLabel);

            var booksLanguageLabel = new Label
            {
                Content = "Мова: ",
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            wrapPanel.Children.Add(booksLanguageLabel);

            var authorsLabel = new Label
            {
                Content = "Автор: ",
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            wrapPanel.Children.Add(authorsLabel);

            genresComboBox = new ComboBox
            {
                Name = $"GenresComboBox",
                SelectedIndex = 0,
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            genresComboBox.Items.Add(CreateComboBoxItem("Усі", null));
            foreach (var genre in genres)
            {
                genresComboBox.Items.Add(CreateComboBoxItem(genre.Name.Trim(), genre.id_genre));
            }
            wrapPanel.Children.Add(genresComboBox);

            booksYearComboBox = new ComboBox
            {
                Name = $"BooksYearComboBox",
                SelectedIndex = 0,
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            booksYearComboBox.Items.Add(CreateComboBoxItem("Усі", null));
            foreach (var year in booksYear)
            {
                booksYearComboBox.Items.Add(CreateComboBoxItem($"{year}", year));
            }
            wrapPanel.Children.Add(booksYearComboBox);

            booksLanguageComboBox = new ComboBox
            {
                Name = $"BooksLanguageComboBox",
                SelectedIndex = 0,
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            booksLanguageComboBox.Items.Add(CreateComboBoxItem("Усі", null));
            foreach (var language in booksLanguage)
            {
                booksLanguageComboBox.Items.Add(CreateComboBoxItem(language, language));
            }
            wrapPanel.Children.Add(booksLanguageComboBox);

            authorsComboBox = new ComboBox
            {
                Name = $"AuthorsComboBox",
                SelectedIndex = 0,
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            authorsComboBox.Items.Add(CreateComboBoxItem("Усі", null));
            foreach (var author in authors)
            {
                authorsComboBox.Items.Add(CreateComboBoxItem($"{author.LastName.Trim()} {author.FirstName.Trim()}", author.id_author));
            }
            wrapPanel.Children.Add(authorsComboBox);

            Label publishersLabel = new Label
            {
                Content = "Видавництво: ",
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 500, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            wrapPanel.Children.Add(publishersLabel);

            publishersComboBox = new ComboBox
            {
                Name = $"PublishersComboBox",
                SelectedIndex = 0,
                Height = 30,
                Width = 150,
                Margin = new Thickness(10, 10, 10, 10),
                VerticalAlignment = VerticalAlignment.Top
            };
            publishersComboBox.Items.Add(CreateComboBoxItem("Усі", null));
            foreach (var publisher in publishers)
            {
                publishersComboBox.Items.Add(CreateComboBoxItem(publisher.Name.Trim(), publisher.id_publisher));
            }
            wrapPanel.Children.Add(publishersComboBox);
        }
    }
    private void FilterButton_Click(object sender, RoutedEventArgs e)
    {
        if (BookGrid.Children.Contains(wrapPanel))
        {
            BookGrid.Children.Remove(wrapPanel);
        }
        else
        {
            BookGrid.Children.Add(wrapPanel);
        }
    }
    private void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        sortSelectedItem = (ComboBoxItem)SortComboBox.Items[SortComboBox.SelectedIndex];
        genresSelectedItem = (ComboBoxItem)genresComboBox.Items[genresComboBox.SelectedIndex];
        booksYearSelectedItem = (ComboBoxItem)booksYearComboBox.Items[booksYearComboBox.SelectedIndex];
        booksLanguageSelectedItem = (ComboBoxItem)booksLanguageComboBox.Items[booksLanguageComboBox.SelectedIndex];
        authorsSelectedItem = (ComboBoxItem)authorsComboBox.Items[authorsComboBox.SelectedIndex];
        publishersSelectedItem = (ComboBoxItem)publishersComboBox.Items[publishersComboBox.SelectedIndex];
        BookCatalogFrame.Content = new BookCatalogPage(sortSelectedItem.Content.ToString(), genresSelectedItem.Content.ToString(), booksYearSelectedItem.Content.ToString(), booksLanguageSelectedItem.Content.ToString(), authorsSelectedItem.Content.ToString(), publishersSelectedItem.Content.ToString(), this, User);
    }
    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (WindowComboBox.SelectedIndex == 0)
        {
            UserWindow userWindow = new UserWindow(User);
            this.Visibility = Visibility.Hidden;
            userWindow.Show();
        }
        else if (WindowComboBox.SelectedIndex == 2)
        {
            BookSearchWindow bookSearchWindow = new BookSearchWindow(User);
            this.Visibility = Visibility.Hidden;
            bookSearchWindow.Show();
        }
        else if (WindowComboBox.SelectedIndex == 3)
        {
            ShowWindow showWindow = new ShowWindow(User);
            this.Visibility = Visibility.Hidden;
            showWindow.Show();
        }
        else if (WindowComboBox.SelectedIndex == 4)
        {
            MainWindow mainWindow = new MainWindow();
            this.Visibility = Visibility.Hidden;
            mainWindow.Show();
        }
    }

    private static ComboBoxItem CreateComboBoxItem(string content, object? tag)
    {
        return new ComboBoxItem
        {
            Content = content,
            Tag = tag
        };
    }
}
