using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using MessengerApiLibrary;

namespace MessengerClient
{
    public partial class MainWindow : Window
    {
        private readonly ApiClient _apiClient = new ApiClient();
        private readonly ObservableCollection<Message> _messages = new ObservableCollection<Message>();
        private DispatcherTimer _timer;
        private string _currentUsername = "";
        private const string UsernameFilePath = "username.txt";

        public MainWindow()
        {
            InitializeComponent();
            MessagesListBox.ItemsSource = _messages;
            
            LoadUsername();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(2);
            _timer.Tick += Timer_Tick;
            _timer.Start();
            
            _ = LoadMessages();
        }

        private void LoadUsername()
        {
            if (File.Exists(UsernameFilePath))
            {
                _currentUsername = File.ReadAllText(UsernameFilePath).Trim();
                UsernameTextBox.Text = _currentUsername;
                LockUsername();
            }
            else
            {
                // Если файла нет, ставим пустое значение, чтобы пользователь ввел
                UsernameTextBox.Text = "";
            }
        }

        private void LockUsername()
        {
            UsernameTextBox.IsEnabled = false;
            SetUsernameButton.IsEnabled = false;
        }

        private async void Timer_Tick(object? sender, EventArgs e)
        {
            await LoadMessages();
        }

        private async Task LoadMessages()
        {
            try
            {
                var messages = await _apiClient.GetMessagesAsync();
                if (messages != null)
                {
                    _messages.Clear();
                    foreach (var msg in messages)
                    {
                        _messages.Add(msg);
                    }
                    
                    if (_messages.Count > 0)
                    {
                        var lastItem = _messages[_messages.Count - 1];
                        MessagesListBox.ScrollIntoView(lastItem);
                    }
                }
            }
            catch
            {
                // Silently ignore connection errors during polling
            }
        }

        private void SetUsernameButton_Click(object sender, RoutedEventArgs e)
        {
            var text = UsernameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Имя пользователя не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentUsername = text;
            File.WriteAllText(UsernameFilePath, _currentUsername);
            LockUsername();
            MessageBox.Show($"Имя пользователя сохранено: {_currentUsername}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void MessageInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            var text = MessageInputTextBox.Text.Trim();
            if (string.IsNullOrEmpty(text) || text == "ПОле для ввода сообщений")
                return;

            if (string.IsNullOrEmpty(_currentUsername))
            {
                MessageBox.Show("Сначала установите имя пользователя.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var success = await _apiClient.SendMessageAsync(_currentUsername, text);
                if (success)
                {
                    MessageInputTextBox.Text = string.Empty;
                    await LoadMessages();
                }
                else
                {
                    MessageBox.Show("Ошибка при отправке сообщения сервером.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось подключиться к серверу API\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MessageInputTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (MessageInputTextBox.Text == "ПОле для ввода сообщений")
            {
                MessageInputTextBox.Text = "";
            }
        }

        private void MessageInputTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageInputTextBox.Text))
            {
                MessageInputTextBox.Text = "ПОле для ввода сообщений";
            }
        }
    }
}