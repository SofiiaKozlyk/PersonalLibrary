using ClassLibrary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Data;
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
        private string Action;
        public ShowPage(string table, string action)
        {
            InitializeComponent();
            Table = table;
            Action = action;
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
            if (Table == "AddBook")
            {
                TableDataGrid.Columns[0].IsReadOnly = true;
                TableDataGrid.Columns[1].IsReadOnly = true;
            }
            else
            {
                TableDataGrid.Columns[0].IsReadOnly = true;
            }
            
            if (Action == "Видалити")
            {
                using (ApplicationContext db = new ApplicationContext())
                {
                    var selectedObject = TableDataGrid.SelectedItem;
                    string zeroColumnName = TableDataGrid.Columns[0].Header.ToString();
                    var zeroColumnValue = selectedObject.GetType().GetProperty(zeroColumnName).GetValue(selectedObject, null);
                    if (Table == "AddBook")
                    {
                        string firstColumnName = TableDataGrid.Columns[1].Header.ToString();
                        var firstColumnValue = selectedObject.GetType().GetProperty(firstColumnName).GetValue(selectedObject, null);
                        //MessageBox.Show($"{$"DELETE FROM [{Table}] WHERE {zeroColumnName} = {zeroColumnValue} AND {firstColumnName} = {firstColumnValue}"}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                        db.Database.ExecuteSqlRaw($"DELETE FROM [{Table}] WHERE {zeroColumnName} = {zeroColumnValue} AND {firstColumnName} = {firstColumnValue}");

                    }
                    else
                    {
                        //MessageBox.Show($"DELETE FROM [{Table}] WHERE {zeroColumnName} = {zeroColumnValue}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                        db.Database.ExecuteSqlRaw($"DELETE FROM [{Table}] WHERE {zeroColumnName} = {zeroColumnValue}");
                    }

                }
                TableDataGrid.Items.Refresh();

            }   
        }
        private void TableDataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if(Action == "Змінити")
            {
                using (ApplicationContext db = new ApplicationContext())
                {
                    string columnName = e.Column.Header.ToString();
                    string editedValue = (e.EditingElement as TextBox).Text;
                    var selectedObject = TableDataGrid.SelectedItem;
                    string zeroColumnName = TableDataGrid.Columns[0].Header.ToString();
                    var zeroColumnValue = selectedObject.GetType().GetProperty(zeroColumnName).GetValue(selectedObject, null);
                    if(Table == "AddBook")
                    {
                        string firstColumnName = TableDataGrid.Columns[1].Header.ToString();
                        var firstColumnValue = selectedObject.GetType().GetProperty(firstColumnName).GetValue(selectedObject, null);
                        //MessageBox.Show($"UPDATE [{Table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue} AND {firstColumnName} = {firstColumnValue}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);

                        db.Database.ExecuteSqlRaw($"UPDATE [{Table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue} AND {firstColumnName} = {firstColumnValue}");

                    }
                    else
                    {

                        //MessageBox.Show($"UPDATE [{Table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                        db.Database.ExecuteSqlRaw($"UPDATE [{Table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue}");
                    }


                    //MessageBox.Show($"UPDATE [{Table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                   // db.Database.ExecuteSqlRaw($"UPDATE [{Table}] SET {columnName} = '{editedValue}' WHERE {zeroColumnName} = {zeroColumnValue}");
                }
            }
            //int rowIndex = e.Row.GetIndex();
           // int colIndex = e.Column.DisplayIndex;
        }

    }
}
