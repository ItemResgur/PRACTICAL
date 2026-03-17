using System.IO;
using System.Windows;
using System.Windows.Input;

namespace CalculatorApp
{
    public partial class MainWindow : Window
    {
        private double memory = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private bool TryGetNumbers(out double first, out double second)
        {
            first = 0;
            second = 0;

            if (!double.TryParse(FirstNumberTextBox.Text, out first))
            {
                MessageBox.Show("Введите корректное первое число!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!double.TryParse(SecondNumberTextBox.Text, out second))
            {
                MessageBox.Show("Введите корректное второе число!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private bool TryGetFirstNumber(out double first)
        {
            first = 0;

            if (!double.TryParse(FirstNumberTextBox.Text, out first))
            {
                MessageBox.Show("Введите корректное первое число!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ShowResult(double result, string expression)
        {
            ResultTextBox.Text = result.ToString();
            HistoryListBox.Items.Add($"{expression} = {result}");
            HistoryListBox.ScrollIntoView(HistoryListBox.Items[HistoryListBox.Items.Count - 1]);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out double first, out double second))
                ShowResult(first + second, $"{first} + {second}");
        }

        private void SubtractButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out double first, out double second))
                ShowResult(first - second, $"{first} - {second}");
        }

        private void MultiplyButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out double first, out double second))
                ShowResult(first * second, $"{first} × {second}");
        }

        private void DivideButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out double first, out double second))
            {
                if (second == 0)
                {
                    MessageBox.Show("Деление на ноль невозможно!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ShowResult(first / second, $"{first} ÷ {second}");
            }
        }

        private void PowerButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out double first, out double second))
                ShowResult(Math.Pow(first, second), $"{first} ^ {second}");
        }

        private void SqrtButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetFirstNumber(out double first))
            {
                if (first < 0)
                {
                    MessageBox.Show("Нельзя извлечь корень из отрицательного числа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                ShowResult(Math.Sqrt(first), $"√{first}");
            }
        }

        private void PercentButton_Click(object sender, RoutedEventArgs e)
        {
            if (TryGetNumbers(out double first, out double second))
                ShowResult(first * second / 100, $"{first} × {second}%");
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            FirstNumberTextBox.Text = string.Empty;
            SecondNumberTextBox.Text = string.Empty;
            ResultTextBox.Text = string.Empty;
            FirstNumberTextBox.Focus();
        }

        private void MemoryAdd_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(ResultTextBox.Text, out double value))
            {
                memory += value;
                MessageBox.Show($"В памяти: {memory}", "M+", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MemorySubtract_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(ResultTextBox.Text, out double value))
            {
                memory -= value;
                MessageBox.Show($"В памяти: {memory}", "M-", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MemoryRecall_Click(object sender, RoutedEventArgs e)
        {
            FirstNumberTextBox.Text = memory.ToString();
        }

        private void MemoryClear_Click(object sender, RoutedEventArgs e)
        {
            memory = 0;
            MessageBox.Show("Память очищена", "MC", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SaveHistory_Click(object sender, RoutedEventArgs e)
        {
            if (HistoryListBox.Items.Count == 0)
            {
                MessageBox.Show("История пуста!", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "history.txt");

            using (StreamWriter writer = new StreamWriter(filePath, append: true))
            {
                writer.WriteLine($"--- {DateTime.Now} ---");
                foreach (string item in HistoryListBox.Items)
                    writer.WriteLine(item);
                writer.WriteLine();
            }

            MessageBox.Show($"История сохранена в файл:\n{filePath}", "Сохранено", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Enter:
                    AddButton_Click(sender, e);
                    break;
                case Key.Add:
                    AddButton_Click(sender, e);
                    break;
                case Key.Subtract:
                    SubtractButton_Click(sender, e);
                    break;
                case Key.Multiply:
                    MultiplyButton_Click(sender, e);
                    break;
                case Key.Divide:
                    DivideButton_Click(sender, e);
                    break;
                case Key.Delete:
                    ClearButton_Click(sender, e);
                    break;
            }
        }
    }
}
