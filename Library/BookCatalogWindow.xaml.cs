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

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для BookCatalogWindow.xaml
    /// </summary>
    public partial class BookCatalogWindow : Window
    {
        private ComboBoxItem selectedItem;
        public BookCatalogWindow()
        {
            InitializeComponent();
            SortComboBox.SelectionChanged += SortComboBox_SelectionChanged;
            SortComboBox.SelectedIndex = 0;
            selectedItem = (ComboBoxItem)SortComboBox.Items[SortComboBox.SelectedIndex];
            string sort = (string)selectedItem.Content;
            BookCatalogFrame.Content = new BookCatalogPage(selectedItem.Content.ToString());
        }
        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedItem = (ComboBoxItem)SortComboBox.Items[SortComboBox.SelectedIndex];
            string sort = (string)selectedItem.Content;
            BookCatalogFrame.Content = new BookCatalogPage(selectedItem.Content.ToString());
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Show();
        }
    }
}
