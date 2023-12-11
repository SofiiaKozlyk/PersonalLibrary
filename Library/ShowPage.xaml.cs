using ClassLibrary;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для ShowPage.xaml
    /// </summary>
    public partial class ShowPage : Page
    {
        private string Table;
        public ShowPage(string table)
        {
            InitializeComponent();
            Table = table;
            TableScrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
            TableDataGrid.ColumnWidth = 100;
            //TableDataGrid.ColumnWidth = DataGridLength.Auto;
            TableDataGrid.CellEditEnding += TableDataGrid_CellEditEnding;
            ShowTable();
        }
        private void ShowTable()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                if(Table == "Author")
                {
                    TableDataGrid.ItemsSource = db.Author.ToList();
                }
                else if(Table == "Publisher")
                {
                    TableDataGrid.ItemsSource = db.Publisher.ToList();
                }
                else if (Table == "Genre")
                {
                    TableDataGrid.ItemsSource = db.Genre.ToList();
                }
                else if (Table == "User")
                {
                    TableDataGrid.ItemsSource = db.User.ToList();
                }
                else if (Table == "Book")
                {
                    TableDataGrid.ItemsSource = db.Book.ToList();
                }
                else
                {
                    TableDataGrid.ItemsSource = db.AddBook.ToList();
                }

                //TableDataGrid.ItemsSource = db.Book.ToList();
            }

        }

        private void TableDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TableDataGrid.Columns[0].IsReadOnly = true;
            //string some = "";
            //Book book = (Book)TableDataGrid.SelectedItem;
            //MessageBox.Show($"{TableDataGrid.Columns.Count}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            //MessageBox.Show($"{book.Name}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            /*foreach (var selectedItem in TableDataGrid.SelectedItems)
            {
                some += selectedItem.ToString();
            }
            MessageBox.Show($"{TableDataGrid.SelectedItems}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);*/
        }
        private void TableDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            // Отримання індексів рядка та стовпця змінюваної комірки
            int rowIndex = e.Row.GetIndex();
            string columnName = e.Column.Header.ToString();
            int colIndex = e.Column.DisplayIndex;

            // Отримання значення зміненої комірки
            object editedValue = (e.EditingElement as TextBox)?.Text;
            MessageBox.Show($"{columnName}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            // Ваш код для обробки змін
            //MessageBox.Show($"Змінено комірку в рядку {rowIndex}, стовпці {colIndex}. Нове значення: {editedValue}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            //Console.WriteLine($"Змінено комірку в рядку {rowIndex}, стовпці {colIndex}. Нове значення: {editedValue}");
        }

    }
}
