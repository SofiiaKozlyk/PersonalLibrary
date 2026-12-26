using ClassLibrary;
using ClassLibrary.Entities;
using Library.Services;
using Library.Views.Administration;
using Library.Views.Authentication;
using Library.Views.Users;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Library.Views.Books;

public partial class BookCatalogWindow : Window
{
    WrapPanel wrapPanel;
    public ComboBox genresComboBox;
    public ComboBox booksYearComboBox;
    public ComboBox booksLanguageComboBox;
    public ComboBox authorsComboBox;
    public ComboBox publishersComboBox;

    private readonly User _user;
    private readonly IWindowNavigationService _navigationService;
    private readonly IPageNavigationService _pageNavigationService;

    public BookCatalogWindow(User user, IWindowNavigationService navigationService, IPageNavigationService pageNavigationService)
    {
        InitializeComponent();
        AddFilter();
        SortComboBox.SelectedIndex = 0;
        _user = user;
        _navigationService = navigationService;
        _pageNavigationService = pageNavigationService;

        CreateBookCatalogPage();
        if (_user.Status.Trim() != "Admin")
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
        CreateBookCatalogPage();
    }

    private void WindowComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        switch (WindowComboBox.SelectedIndex)
        {
            case 0:
                _navigationService.NavigateTo<UserWindow>(this, _user);
                break;

            case 2:
                _navigationService.NavigateTo<BookSearchWindow>(this, _user);
                break;

            case 3:
                _navigationService.NavigateTo<ShowWindow>(this, _user);
                break;

            case 4:
                _navigationService.NavigateTo<MainWindow>(this);
                break;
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

    private void CreateBookCatalogPage()
    {
        string sort = ((ComboBoxItem)SortComboBox.SelectedItem).Content.ToString();
        int? genreId = GetSelectedId(genresComboBox);
        int? year = GetSelectedYear();
        string language = GetSelectedLanguage();
        int? authorId = GetSelectedId(authorsComboBox);
        int? publisherId = GetSelectedId(publishersComboBox);

        _pageNavigationService.NavigateTo<BookCatalogPage>(BookCatalogFrame,
            new BookCatalogPageParameters
            {
                SortItem = sort,
                GenreId = genreId,
                Year = year,
                Language = language,
                AuthorId = authorId,
                PublisherId = publisherId,
                Window = this,
                User = _user
            });
    }

    internal int? GetSelectedId(ComboBox comboBox)
    {
        return ((ComboBoxItem)comboBox.SelectedItem).Tag as int?;
    }

    internal int? GetSelectedYear()
    {
        var selectedItem = (ComboBoxItem)booksYearComboBox.SelectedItem;
        return int.TryParse(selectedItem.Content.ToString(), out int year) ? year : null;
    }

    internal string GetSelectedLanguage()
    {
        return ((ComboBoxItem)booksLanguageComboBox.SelectedItem).Tag as string;
    }
}
