using HashApp.Database;
using HashApp.Services;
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

namespace HashApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для Registers.xaml
    /// </summary>
    public partial class Registers : Window
    {
        public Registers()
        {
            InitializeComponent();
        }

        private bool IsFullData()
        {
            if (string.IsNullOrWhiteSpace(tbUsername.Text) || string.IsNullOrWhiteSpace(tbPassword.Text))
                return false;
            return true;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFullData())
            {
                MessageBox.Show("Не все данные заполнены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string hashPassword = HashService.GetMD5Hash(tbPassword.Text);

            HashAppEntities db = HashAppEntities.GetContext();

            Users new_user = new Users { username = tbUsername.Text, password_hash = hashPassword };

            db.Users.Add(new_user);
            db.SaveChanges();

            MessageBox.Show("Успешная регистрация", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnAuth_Click(object sender, RoutedEventArgs e)
        {
            MainWindow auth = new MainWindow();
            this.Close();
            auth.Show();
        }
    }
}
