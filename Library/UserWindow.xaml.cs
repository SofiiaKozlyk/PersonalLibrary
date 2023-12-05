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
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Логика взаимодействия для UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {
        public UserWindow()
        {
            InitializeComponent();
            LoginWindow login = (LoginWindow)Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();
            FirstNameLabel.Content = $"{login.user[0].FirstName}";
            LastNameLabel.Content = $"{login.user[0].LastName}";
            
        }


    }
}
