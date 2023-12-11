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
using ClassLibrary;
using Microsoft.EntityFrameworkCore;

namespace Library
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            //Show();
        }

        private void HasAccountButton_Click(object sender, RoutedEventArgs e)
        {
            /*BookCatalogWindow loginWindow = new BookCatalogWindow();
            this.Visibility = Visibility.Hidden;
            loginWindow.Show();*/

            /*LoginWindow loginWindow = new LoginWindow();
            this.Visibility = Visibility.Hidden;
            loginWindow.Show();*/

            ShowWindow loginWindow = new ShowWindow();
            this.Visibility = Visibility.Hidden;
            loginWindow.Show();
        }
        /*public void Show()
{
   using (ApplicationContext db = new ApplicationContext())
   {
       *//*TextBox t = Text;
       var users = db.Author.ToList();*//*
       var user = db.Author.FromSqlRaw("SELECT * FROM Author ORDER BY LastName DESC").ToList();
       Text.Text += "Users list: ";
       foreach (Author a in user)
           Text.Text += $"{a.LastName}";

   }
}*/

        /*public void Show()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                TextBox t = FirstNameText;
                var users = db.Author.ToList();
                t.Text += "Users list: ";
                foreach (Author a in users)
                    t.Text += $"{a.LastName}";

            }
        }*/

    }
}
