using System;
using System.Collections.ObjectModel;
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

        public MainWindow()
        {
            InitializeComponent();
            MessagesListBox.ItemsSource = _messages;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(2);
            _timer.Tick += Timer_Tick;
            _timer.Start();
            
            _ = LoadMessages();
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

            if (string.IsNullOrEmpty(AuthData.Token))
            {
                MessageBox.Show("Вы не авторизованы. Токен отсутствует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Отправляем токен из статического класса
                var success = await _apiClient.SendMessageAsync(AuthData.Token, text);
                if (success)
                {
                    MessageInputTextBox.Text = string.Empty;
                    await LoadMessages();
                }
                else
                {
                    MessageBox.Show("Ошибка при отправке сообщения сервером. Возможно, токен устарел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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