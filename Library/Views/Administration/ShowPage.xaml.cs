using ClassLibrary.Entities;
using ClassLibrary.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace Library.Views.Administration;

public partial class ShowPage : Page
{
    private readonly string _table;
    private readonly string _action;
    private readonly IAuthorRepository _authorRepository;
    private readonly IPublisherRepository _publisherRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly IUserRepository _userRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUserBookRepository _userBookRepository;

    public ShowPage(string table, string action, IAuthorRepository authorRepository, IPublisherRepository publisherRepository, IGenreRepository genreRepository,
        IUserRepository userRepository, IBookRepository bookRepository, IUserBookRepository userBookRepository)
    {
        InitializeComponent();
        _table = table;
        _action = action;
        _authorRepository = authorRepository;
        _publisherRepository = publisherRepository;
        _genreRepository = genreRepository;
        _userRepository = userRepository;
        _bookRepository = bookRepository;
        _userBookRepository = userBookRepository;

        DeleteButton.Visibility = _action == "Видалити" ? Visibility.Visible : Visibility.Collapsed;
        TableDataGrid.IsReadOnly = _action != "Змінити";

        ShowTable();
    }

    private void ShowTable()
    {
        TableDataGrid.ItemsSource = _table switch
        {
            "Author" => _authorRepository.GetAll(),
            "Publisher" => _publisherRepository.GetAll(),
            "Genre" => _genreRepository.GetAll(),
            "User" => _userRepository.GetAll(),
            "Book" => _bookRepository.GetAll(),
            "AddBook" => _userBookRepository.GetAll(),
            _ => throw new ArgumentException("Невідома таблиця.")
        };
    }

    private void TableDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (TableDataGrid.SelectedItem == null)
            return;

        int readOnlyColumnsCount = _table == "AddBook" ? 2 : 1;
        for (int i = 0; i < readOnlyColumnsCount && i < TableDataGrid.Columns.Count; i++)
        {
            TableDataGrid.Columns[i].IsReadOnly = true;
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedObject = TableDataGrid.SelectedItem;
        if (selectedObject == null)
        {
            MessageBox.Show("Виберіть запис для видалення!");
            return;
        }

        var result = MessageBox.Show("Ви дійсно хочете видалити цей запис?", "Підтвердження видалення",
            MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        DeleteSelected(selectedObject);
        ShowTable();
    }

    private void TableDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        if (_action != "Змінити" || e.EditAction != DataGridEditAction.Commit)
            return;

        if (e.Column is not DataGridBoundColumn column || column.Binding is not Binding binding)
            return;

        string propertyName = binding.Path?.Path;
        if (string.IsNullOrWhiteSpace(propertyName) || propertyName.Contains('.'))
            return;

        var selectedObject = e.Row.Item;
        Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            try
            {
                UpdateSelected(selectedObject, propertyName);
                ShowTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося зберегти зміни: {ex.Message}", "Помилка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                ShowTable();
            }
        }));
    }

    private void DeleteSelected(object entity)
    {
        switch (_table)
        {
            case "Author":
                _authorRepository.Delete((Author)entity);
                break;

            case "Publisher":
                _publisherRepository.Delete((Publisher)entity);
                break;

            case "Genre":
                _genreRepository.Delete((Genre)entity);
                break;

            case "User":
                _userRepository.Delete((User)entity);
                break;

            case "Book":
                _bookRepository.Delete((Book)entity);
                break;

            case "AddBook":
                _userBookRepository.Delete((AddBook)entity);
                break;

            default:
                throw new ArgumentException("Невідома таблиця.");
        }
    }

    private void UpdateSelected(object entity, string propertyName)
    {
        switch (_table)
        {
            case "Author":
                _authorRepository.Update((Author)entity, propertyName);
                break;

            case "Publisher":
                _publisherRepository.Update((Publisher)entity, propertyName);
                break;

            case "Genre":
                _genreRepository.Update((Genre)entity, propertyName);
                break;

            case "User":
                _userRepository.Update((User)entity, propertyName);
                break;

            case "Book":
                _bookRepository.Update((Book)entity, propertyName);
                break;

            case "AddBook":
                _userBookRepository.Update((AddBook)entity, propertyName);
                break;

            default:
                throw new ArgumentException("Невідома таблиця.");
        }
    }
}
