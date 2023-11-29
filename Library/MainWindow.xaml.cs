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
