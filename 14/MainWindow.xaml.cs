using System.Windows;

namespace OrderCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void PlaceOrderButton_Click(object sender, RoutedEventArgs e)
        {
            string clientName = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(clientName))
            {
                MessageBox.Show("Пожалуйста, введите имя клиента!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderWindow orderWindow = new OrderWindow(clientName);
            bool? result = orderWindow.ShowDialog();

            if (result == true)
            {
                ResultLabel.Text = $"Заказ оформлен! Итоговая сумма: {orderWindow.TotalAmount} руб.";
            }
            else
            {
                ResultLabel.Text = "Заказ отменён.";
            }
        }
    }
}
