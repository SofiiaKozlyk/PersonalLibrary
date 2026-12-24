using ClassLibrary;
using ClassLibrary.Entities;
using ClassLibrary.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Library;

public partial class ShowPage : Page
{
    private readonly string _table;
    private readonly string _action;
    private readonly AuthorRepository _authorRepository = new();
    private readonly PublisherRepository _publisherRepository = new();
    private readonly GenreRepository _genreRepository = new();
    private readonly UserRepository _userRepository = new();
    private readonly BookRepository _bookRepository = new();
    private readonly UserBookRepository _userBookRepository = new();

    public ShowPage(string table, string action)
    {
        InitializeComponent();
        _table = table;
        _action = action;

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
        if(_action == "Змінити")
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                string columnName = e.Column.Header.ToString();
                string editedValue = (e.EditingElement as TextBox).Text;
                var selectedObject = TableDataGrid.SelectedItem;
                string zeroColumnName = TableDataGrid.Columns[0].Header.ToString();
                var zeroColumnValue = selectedObject.GetType().GetProperty(zeroColumnName).GetValue(selectedObject, null);
                if(_table == "AddBook")
                {
                    string firstColumnName = TableDataGrid.Columns[1].Header.ToString();
                    var firstColumnValue = selectedObject.GetType().GetProperty(firstColumnName).GetValue(selectedObject, null);
                    db.Database.ExecuteSqlRaw($"UPDATE [{_table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue} AND {firstColumnName} = {firstColumnValue}");
                }
                else
                {
                    db.Database.ExecuteSqlRaw($"UPDATE [{_table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue}");
                }
            }
        }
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
}
