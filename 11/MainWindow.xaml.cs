using System.Windows;
using System.Windows.Input;

namespace TodoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddTask();
        }

        private void TaskInputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AddTask();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу для удаления.", "Ничего не выбрано",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            TaskListBox.Items.Remove(TaskListBox.SelectedItem);
            UpdateCounter();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.Items.Count == 0) return;

            var answer = MessageBox.Show("Очистить весь список задач?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer == MessageBoxResult.Yes)
            {
                TaskListBox.Items.Clear();
                UpdateCounter();
            }
        }

        private void TaskListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TaskListBox.SelectedItem == null) return;

            string currentText = TaskListBox.SelectedItem.ToString() ?? string.Empty;
            TaskInputBox.Text = currentText;
            TaskListBox.Items.Remove(TaskListBox.SelectedItem);
            TaskInputBox.Focus();
            TaskInputBox.SelectAll();
            UpdateCounter();
        }

        private void AddTask()
        {
            string taskText = TaskInputBox.Text.Trim();

            if (string.IsNullOrEmpty(taskText))
            {
                MessageBox.Show("Введите текст задачи.", "Пустое поле",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TaskListBox.Items.Add(taskText);
            TaskInputBox.Clear();
            TaskInputBox.Focus();
            TaskListBox.ScrollIntoView(TaskListBox.Items[TaskListBox.Items.Count - 1]);
            UpdateCounter();
        }

        private void UpdateCounter()
        {
            CounterBlock.Text = $"Задач: {TaskListBox.Items.Count}";
        }
    }
}
