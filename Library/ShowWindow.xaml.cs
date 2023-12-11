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
            //TablesComboBox.SelectionChanged += TablesComboBox_SelectionChanged;
            //ActionsComboBox.SelectionChanged += ActionsComboBox_SelectionChanged;
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
            DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString(), actionSelectedItem.Content.ToString());
        }


        /*private void TablesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
            DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString(), actionSelectedItem.Content.ToString());
        }

        private void ActionsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            if (ActionsComboBox.SelectedIndex == 3)
            {
                if(tableSelectedItem.Content.ToString() == "Author")
                {
                    DataGridFrame.Content = new AddAuthorPage();
                }
                //DataGridFrame.Content = new AddAuthorPage();
            }
            else
            {
                ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
                DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString(), actionSelectedItem.Content.ToString());
            }
        }*/

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxItem tableSelectedItem = (ComboBoxItem)TablesComboBox.Items[TablesComboBox.SelectedIndex];
            if (ActionsComboBox.SelectedIndex == 3)
            {
                if (tableSelectedItem.Content.ToString() == "Author")
                {
                    DataGridFrame.Content = new AddAuthorPage();
                }
                //DataGridFrame.Content = new AddAuthorPage();
            }
            else
            {
                ComboBoxItem actionSelectedItem = (ComboBoxItem)ActionsComboBox.Items[ActionsComboBox.SelectedIndex];
                DataGridFrame.Content = new ShowPage(tableSelectedItem.Content.ToString(), actionSelectedItem.Content.ToString());
            }
        }
    }
}
