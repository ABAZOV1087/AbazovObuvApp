using ObuvApp;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AbazovObuvApp
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredLogin = LoginTextBox.Text.Trim();
            string enteredPassword = PasswordInputBox.Password.Trim();

            if (string.IsNullOrEmpty(enteredLogin) || string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show("Введите логин и пароль.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Users foundUser = Core.Context.Users.FirstOrDefault(u => u.Login == enteredLogin && u.Password == enteredPassword);
                if (foundUser == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                Core.CurrentUser = foundUser;
                string roleName = foundUser.Roles != null ? foundUser.Roles.RoleName.Trim() : string.Empty;

                if (roleName == "Администратор")
                {
                    Core.MainFrame.Navigate(new AdminProductsPage());
                }
                else if (roleName == "Менеджер")
                {
                    Core.MainFrame.Navigate(new ManagerProductsPage());
                }
                else
                {
                    Core.MainFrame.Navigate(new ClientProductsPage());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            Core.MainFrame.Navigate(new GuestProductsPage());
        }
    }
}
