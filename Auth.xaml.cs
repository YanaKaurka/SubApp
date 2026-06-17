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
using SubApp.Data;

namespace SubApp
{
    /// <summary>
    /// Логика взаимодействия для Auth.xaml
    /// </summary>
    public partial class Auth : Window

    {
        private AppDbContext db = new AppDbContext();
        public Auth()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            var account = db.Accounts.FirstOrDefault(a =>
                a.Login == txtLogin.Text &&
                a.Password == txtPassword.Password);

            if (account == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            MainWindow main = new MainWindow(account);

            main.Show();

            this.Close();
        }

    }
}
