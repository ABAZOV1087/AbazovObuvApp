using ObuvApp;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace AbazovObuvApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Core.MainFrame = MainFrame;
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            Page currentPage = e.Content as Page;
            if (currentPage != null)
            {
                PageHeaderTextBlock.Text = currentPage.Title;
                this.Title = "ООО «Обувь» — " + currentPage.Title;
            }

            if (e.Content is LoginPage)
            {
                UserSessionPanel.Visibility = Visibility.Collapsed;
                UserFullNameTextBlock.Text = string.Empty;
            }
            else
            {
                UserSessionPanel.Visibility = Visibility.Visible;
                if (Core.CurrentUser != null)
                {
                    string middleName = Core.CurrentUser.MiddleName ?? string.Empty;
                    string fullName = Core.CurrentUser.LastName + " " + Core.CurrentUser.FirstName + " " + middleName;
                    UserFullNameTextBlock.Text = fullName.Trim();
                }
                else
                {
                    UserFullNameTextBlock.Text = "Гость";
                }
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            MainFrame.Navigate(new LoginPage());
        }
    }
}
