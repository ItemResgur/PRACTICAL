using System.Windows;
using MessengerApiLibrary;

namespace MessengerClient
{
    public partial class LoginWindow : Window
    {
        private readonly ApiClient _apiClient = new ApiClient();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LoginButton.IsEnabled = false;
            RegisterButton.IsEnabled = false;

            var result = await _apiClient.LoginAsync(username, password);

            if (result.Success)
            {
                // Сохраняем токен в статический класс по заданию
                AuthData.Token = result.Token;
                
                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show($"Ошибка входа: {result.Error}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                LoginButton.IsEnabled = true;
                RegisterButton.IsEnabled = true;
            }
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RegisterButton.IsEnabled = false;
            LoginButton.IsEnabled = false;

            var result = await _apiClient.RegisterAsync(username, password);

            if (result.Success)
            {
                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show($"Ошибка регистрации: {result.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            RegisterButton.IsEnabled = true;
            LoginButton.IsEnabled = true;
        }
    }
}