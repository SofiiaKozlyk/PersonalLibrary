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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Library
{
    public partial class ShowStatisticsPage : Page
    {
        public ShowStatisticsPage()
        {
            InitializeComponent();
            using (ApplicationContext db = new ApplicationContext())
            {
                List<Statistics> topUsers = db.Statistics.FromSqlRaw($"EXEC procTopUsers").ToList();
                if(topUsers.Count > 0)
                {
                    List<User> topUser1 = db.User.FromSqlRaw($"Select * FROM [User] Where id_user = {topUsers[0].Id}").ToList();
                    List<User> topUser2 = db.User.FromSqlRaw($"Select * FROM [User] Where id_user = {topUsers[1].Id}").ToList();
                    List<User> topUser3 = db.User.FromSqlRaw($"Select * FROM [User] Where id_user = {topUsers[2].Id}").ToList();
                    TopUser1Label.Content += $"{topUser1[0].FirstName.Trim()} {topUser1[0].LastName.Trim()}";
                    TopUser2Label.Content += $"{topUser2[0].FirstName.Trim()} {topUser2[0].LastName.Trim()}";
                    TopUser3Label.Content += $"{topUser3[0].FirstName.Trim()} {topUser3[0].LastName.Trim()}";
                }
                List<Statistics> topBooks = db.Statistics.FromSqlRaw($"EXEC procTopBook").ToList();
                if(topBooks.Count > 0)
                {
                    List<Book> topBook1 = db.Book.FromSqlRaw($"Select * FROM [Book] Where id_book = {topBooks[0].Id}").ToList();
                    List<Book> topBook2 = db.Book.FromSqlRaw($"Select * FROM [Book] Where id_book = {topBooks[1].Id}").ToList();
                    List<Book> topBook3 = db.Book.FromSqlRaw($"Select * FROM [Book] Where id_book = {topBooks[2].Id}").ToList();
                    TopBook1Label.Content += $"{topBook1[0].Name.Trim()}";
                    TopBook2Label.Content += $"{topBook2[0].Name.Trim()}";
                    TopBook3Label.Content += $"{topBook3[0].Name.Trim()}";
                }
            }
        }
    }
}
