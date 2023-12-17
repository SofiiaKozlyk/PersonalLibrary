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
using static System.Reflection.Metadata.BlobBuilder;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookCatalogWindow.xaml
    /// </summary>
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
            // SortComboBox.SelectionChanged += SortComboBox_SelectionChanged;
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
            //AddFilter();
        }
        /*private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            *//*sortSelectedItem = (ComboBoxItem)SortComboBox.Items[SortComboBox.SelectedIndex];
            BookCatalogFrame.Content = new BookCatalogPage(sortSelectedItem.Content.ToString());*//*
        }*/
        private void AddFilter()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var genres = db.Genre.FromSqlRaw("SELECT * FROM Genre ORDER BY Name ASC").ToList();
                var booksYear = db.Book.FromSqlRaw("SELECT * FROM Book ORDER BY PublicationYear ASC").ToList();
                var booksLanguage = db.Book.FromSqlRaw("SELECT * FROM Book ORDER BY Language ASC").ToList();
                var authors = db.Author.FromSqlRaw("SELECT * FROM Author ORDER BY LastName ASC").ToList();
                var publishers = db.Publisher.FromSqlRaw("SELECT * FROM Publisher ORDER BY Name ASC").ToList();

                List<string> genresList = new List<string>();
                foreach (Genre item in genres)
                {
                    if (!genresList.Contains(item.Name.Trim()))
                    {
                        genresList.Add(item.Name.Trim());
                    }
                }
                List<int> booksYearList = new List<int>();
                foreach (Book item in booksYear)
                {
                    if (!booksYearList.Contains(item.PublicationYear))
                    {
                        booksYearList.Add(item.PublicationYear);
                    }
                }
                List<string> booksLanguageList = new List<string>();
                foreach (Book item in booksLanguage)
                {
                    if (!booksLanguageList.Contains(item.Language.Trim()))
                    {
                        booksLanguageList.Add(item.Language.Trim());
                    }
                }
                List<string> authorsList = new List<string>();
                foreach (Author item in authors)
                {
                    var author = $"{item.LastName.Trim()} {item.FirstName.Trim()}";
                    if (!authorsList.Contains(author))
                    {
                        authorsList.Add(author);
                    }
                }
                List<string> publishersList = new List<string>();
                foreach (Publisher item in publishers)
                {
                    if (!publishersList.Contains(item.Name.Trim()))
                    {
                        publishersList.Add(item.Name.Trim());
                    }
                }


                wrapPanel = new WrapPanel();
                wrapPanel.Orientation = Orientation.Horizontal;
                wrapPanel.Height = 250;
                wrapPanel.Width = 700;
                wrapPanel.Background = new SolidColorBrush(Colors.White);
                wrapPanel.VerticalAlignment = VerticalAlignment.Top;
                Grid.SetRow(wrapPanel, 1);

                Label genresLabel = new Label();
                genresLabel.Content = "Жанр: ";
                genresLabel.Height = 30;
                genresLabel.Width = 150;
                genresLabel.Margin = new Thickness(10, 10, 10, 10);
                genresLabel.VerticalAlignment = VerticalAlignment.Top;
                wrapPanel.Children.Add(genresLabel);

                Label booksYearLabel = new Label();
                booksYearLabel.Content = "Рік публікації: ";
                booksYearLabel.Height = 30;
                booksYearLabel.Width = 150;
                booksYearLabel.Margin = new Thickness(10, 10, 10, 10);
                booksYearLabel.VerticalAlignment = VerticalAlignment.Top;
                wrapPanel.Children.Add(booksYearLabel);

                Label booksLanguageLabel = new Label();
                booksLanguageLabel.Content = "Мова: ";
                booksLanguageLabel.Height = 30;
                booksLanguageLabel.Width = 150;
                booksLanguageLabel.Margin = new Thickness(10, 10, 10, 10);
                booksLanguageLabel.VerticalAlignment = VerticalAlignment.Top;
                wrapPanel.Children.Add(booksLanguageLabel);

                Label authorsLabel = new Label();
                authorsLabel.Content = "Автор: ";
                authorsLabel.Height = 30;
                authorsLabel.Width = 150;
                authorsLabel.Margin = new Thickness(10, 10, 10, 10);
                authorsLabel.VerticalAlignment = VerticalAlignment.Top;
                wrapPanel.Children.Add(authorsLabel);

                genresComboBox = new ComboBox();
                genresComboBox.Name = $"GenresComboBox";
                genresComboBox.SelectedIndex = 0;
                genresComboBox.Height = 30;
                genresComboBox.Width = 150;
                genresComboBox.Margin = new Thickness(10, 10, 10, 10);
                genresComboBox.VerticalAlignment = VerticalAlignment.Top;
                ComboBoxItem genresitem0 = new ComboBoxItem();
                genresitem0.Content = $"Усі";
                genresComboBox.Items.Add(genresitem0);
                for (int i = 1; i < genresList.Count + 1; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{genresList[i - 1]}";
                    genresComboBox.Items.Add(item);

                }
                wrapPanel.Children.Add(genresComboBox);


                booksYearComboBox = new ComboBox();
                booksYearComboBox.Name = $"BooksYearComboBox";
                booksYearComboBox.SelectedIndex = 0;
                booksYearComboBox.Height = 30;
                booksYearComboBox.Width = 150;
                booksYearComboBox.Margin = new Thickness(10, 10, 10, 10);
                booksYearComboBox.VerticalAlignment = VerticalAlignment.Top;
                ComboBoxItem booksYearitem0 = new ComboBoxItem();
                booksYearitem0.Content = $"Усі";
                booksYearComboBox.Items.Add(booksYearitem0);
                for (int i = 1; i < booksYearList.Count + 1; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{booksYearList[i - 1]}";
                    booksYearComboBox.Items.Add(item);

                }
                wrapPanel.Children.Add(booksYearComboBox);

                booksLanguageComboBox = new ComboBox();
                booksLanguageComboBox.Name = $"BooksLanguageComboBox";
                booksLanguageComboBox.SelectedIndex = 0;
                booksLanguageComboBox.Height = 30;
                booksLanguageComboBox.Width = 150;
                booksLanguageComboBox.Margin = new Thickness(10, 10, 10, 10);
                booksLanguageComboBox.VerticalAlignment = VerticalAlignment.Top;
                ComboBoxItem booksLanguageitem0 = new ComboBoxItem();
                booksLanguageitem0.Content = $"Усі";
                booksLanguageComboBox.Items.Add(booksLanguageitem0);
                for (int i = 1; i < booksLanguageList.Count + 1; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{booksLanguageList[i - 1]}";
                    booksLanguageComboBox.Items.Add(item);

                }
                wrapPanel.Children.Add(booksLanguageComboBox);

                authorsComboBox = new ComboBox();
                authorsComboBox.Name = $"AuthorsComboBox";
                authorsComboBox.SelectedIndex = 0;
                authorsComboBox.Height = 30;
                authorsComboBox.Width = 150;
                authorsComboBox.Margin = new Thickness(10, 10, 10, 10);
                authorsComboBox.VerticalAlignment = VerticalAlignment.Top;
                ComboBoxItem authorsitem0 = new ComboBoxItem();
                authorsitem0.Content = $"Усі";
                authorsComboBox.Items.Add(authorsitem0);
                for (int i = 1; i < authorsList.Count + 1; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{authorsList[i - 1]}";
                    authorsComboBox.Items.Add(item);

                }
                wrapPanel.Children.Add(authorsComboBox);

                Label publishersLabel = new Label();
                publishersLabel.Content = "Видавництво: ";
                publishersLabel.Height = 30;
                publishersLabel.Width = 150;
                publishersLabel.Margin = new Thickness(10, 10, 500, 10);
                publishersLabel.VerticalAlignment = VerticalAlignment.Top;
                wrapPanel.Children.Add(publishersLabel);

                publishersComboBox = new ComboBox();
                publishersComboBox.Name = $"PublishersComboBox";
                publishersComboBox.SelectedIndex = 0;
                publishersComboBox.Height = 30;
                publishersComboBox.Width = 150;
                publishersComboBox.Margin = new Thickness(10, 10, 10, 10);
                publishersComboBox.VerticalAlignment = VerticalAlignment.Top;
                ComboBoxItem publishersitem0 = new ComboBoxItem();
                publishersitem0.Content = $"Усі";
                publishersComboBox.Items.Add(publishersitem0);
                for (int i = 1; i < publishersList.Count + 1; i++)
                {
                    ComboBoxItem item = new ComboBoxItem();
                    item.Content = $"{publishersList[i - 1]}";
                    publishersComboBox.Items.Add(item);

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
                //AddFilter();
            }
            //AddFilter();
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
            // windowSelectedItem = (ComboBoxItem)WindowComboBox.Items[WindowComboBox.SelectedIndex];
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


    }
}
