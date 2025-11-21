using HashApp.Database;
using HashApp.Pages;
using HashApp.Services;
using System.Linq;
using System.Windows;
using System.Windows.Navigation;

namespace HashApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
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
            Registers register = new Registers();
            this.Close();
            register.Show();
        }

        private void btnAuth_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFullData())
            {
                MessageBox.Show("Не все данные заполнены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string hashPassword = HashService.GetMD5Hash(tbPassword.Text);

            HashAppEntities db = HashAppEntities.GetContext();

            Users new_user = new Users { username = tbUsername.Text, password_hash = hashPassword };

            Users find_user = db.Users.FirstOrDefault(x => x.username == tbUsername.Text && x.password_hash == hashPassword);
            if (find_user == null)
            {
                MessageBox.Show("Пользователь с такими данными не существуюет", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Успешная авторизация", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
