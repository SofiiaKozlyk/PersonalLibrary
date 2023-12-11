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
using System.Windows.Shapes;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для ShowWindow.xaml
    /// </summary>
    public partial class ShowWindow : Window
    {
        public ShowWindow()
        {
            InitializeComponent();
            TablesComboBox.SelectionChanged += TablesComboBox_SelectionChanged;
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString());
        }


        private void TablesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString());
        }

    }
}
