using System.Collections.Generic;
using System.Windows;

namespace OrderCalculator
{
    public partial class OrderWindow : Window
    {
        public int TotalAmount { get; private set; }
        private string _clientName;

        public OrderWindow(string clientName)
        {
            InitializeComponent();
            _clientName = clientName;
            WelcomeLabel.Text = $"Добро пожаловать, {_clientName}!";
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            int total = 0;
            if (PizzaCheckBox.IsChecked == true) total += 500;
            if (BurgerCheckBox.IsChecked == true) total += 300;
            if (ColaCheckBox.IsChecked == true) total += 100;

            if (total == 0)
            {
                MessageBox.Show("Пожалуйста, выберите хотя бы одну позицию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TotalAmount = total;
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            List<string> selectedItems = new List<string>();
            if (PizzaCheckBox.IsChecked == true) selectedItems.Add("Пицца - 500 руб.");
            if (BurgerCheckBox.IsChecked == true) selectedItems.Add("Бургер - 300 руб.");
            if (ColaCheckBox.IsChecked == true) selectedItems.Add("Кола - 100 руб.");

            if (selectedItems.Count == 0)
            {
                MessageBox.Show("Ничего не выбрано для просмотра деталей.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DetailsWindow detailsWindow = new DetailsWindow(selectedItems);
            detailsWindow.Owner = this;
            detailsWindow.Show(); // Немодальное окно
        }
    }
}
