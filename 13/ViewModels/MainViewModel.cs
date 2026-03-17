using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using TaskPlanner.Models;

namespace TaskPlanner.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DispatcherTimer _timer;
        private readonly ICollectionView _tasksView;
        private readonly string _saveFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tasks.json");

        private string _currentTime = string.Empty;
        private string _newTaskTitle = string.Empty;
        private DateTime _newTaskDeadline = DateTime.Now.AddDays(1).Date;
        private string _newTaskTimeStr = "23:59";
        private string _filterMode = "All";

        public ObservableCollection<TaskItem> Tasks { get; } = new();
        public ICollectionView TasksView => _tasksView;

        public string CurrentTime
        {
            get => _currentTime;
            set { _currentTime = value; OnPropertyChanged(nameof(CurrentTime)); }
        }

        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set { _newTaskTitle = value; OnPropertyChanged(nameof(NewTaskTitle)); }
        }

        public DateTime NewTaskDeadline
        {
            get => _newTaskDeadline;
            set { _newTaskDeadline = value; OnPropertyChanged(nameof(NewTaskDeadline)); }
        }

        public string NewTaskTimeStr
        {
            get => _newTaskTimeStr;
            set { _newTaskTimeStr = value; OnPropertyChanged(nameof(NewTaskTimeStr)); }
        }

        public bool FilterAll
        {
            get => _filterMode == "All";
            set { if (value) SetFilter("All"); }
        }

        public bool FilterActive
        {
            get => _filterMode == "Active";
            set { if (value) SetFilter("Active"); }
        }

        public bool FilterOverdue
        {
            get => _filterMode == "Overdue";
            set { if (value) SetFilter("Overdue"); }
        }

        public bool FilterCompleted
        {
            get => _filterMode == "Completed";
            set { if (value) SetFilter("Completed"); }
        }

        public string TaskCounts
        {
            get
            {
                int active = Tasks.Count(t => !t.IsCompleted && !t.IsOverdue);
                int overdue = Tasks.Count(t => t.IsOverdue);
                int done = Tasks.Count(t => t.IsCompleted);
                return $"Всего: {Tasks.Count}  |  Активных: {active}  |  Просрочено: {overdue}  |  Выполнено: {done}";
            }
        }

        public RelayCommand AddTaskCommand { get; }
        public RelayCommand<TaskItem> RemoveTaskCommand { get; }
        public RelayCommand<TaskItem> CompleteTaskCommand { get; }

        public MainViewModel()
        {
            _tasksView = CollectionViewSource.GetDefaultView(Tasks);
            _tasksView.Filter = TaskFilter;

            Tasks.CollectionChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(TaskCounts));
                SaveTasks();
            };

            AddTaskCommand = new RelayCommand(
                _ => AddTask(),
                _ => !string.IsNullOrWhiteSpace(NewTaskTitle)
            );

            RemoveTaskCommand = new RelayCommand<TaskItem>(task =>
            {
                if (task != null) Tasks.Remove(task);
            });

            CompleteTaskCommand = new RelayCommand<TaskItem>(task =>
            {
                if (task == null) return;
                task.IsCompleted = true;
                task.Refresh();
                _tasksView.Refresh();
                OnPropertyChanged(nameof(TaskCounts));
                SaveTasks();
            });

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += OnTimerTick;
            _timer.Start();
            UpdateCurrentTime();

            LoadTasks();

            if (Tasks.Count == 0)
                LoadSampleData();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            UpdateCurrentTime();
            foreach (var task in Tasks)
                task.Refresh();
            _tasksView.Refresh();
            OnPropertyChanged(nameof(TaskCounts));
        }

        private void UpdateCurrentTime()
        {
            var culture = new System.Globalization.CultureInfo("ru-RU");
            CurrentTime = DateTime.Now.ToString("dddd, dd MMMM yyyy  |  HH:mm:ss", culture);
        }

        private void AddTask()
        {
            DateTime deadline = NewTaskDeadline.Date;

            if (TimeSpan.TryParse(NewTaskTimeStr, out TimeSpan time))
                deadline = deadline.Add(time);

            Tasks.Add(new TaskItem
            {
                Title = NewTaskTitle.Trim(),
                Deadline = deadline
            });

            NewTaskTitle = string.Empty;
            NewTaskDeadline = DateTime.Now.AddDays(1).Date;
            NewTaskTimeStr = "23:59";
        }

        private void SetFilter(string mode)
        {
            _filterMode = mode;
            _tasksView.Refresh();
            OnPropertyChanged(nameof(FilterAll));
            OnPropertyChanged(nameof(FilterActive));
            OnPropertyChanged(nameof(FilterOverdue));
            OnPropertyChanged(nameof(FilterCompleted));
        }

        private bool TaskFilter(object obj)
        {
            if (obj is not TaskItem task) return false;
            return _filterMode switch
            {
                "Active" => !task.IsCompleted && !task.IsOverdue,
                "Overdue" => task.IsOverdue,
                "Completed" => task.IsCompleted,
                _ => true
            };
        }

        private void SaveTasks()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Tasks.ToList(), options);
                File.WriteAllText(_saveFilePath, json);
            }
            catch { }
        }

        private void LoadTasks()
        {
            try
            {
                if (!File.Exists(_saveFilePath)) return;
                string json = File.ReadAllText(_saveFilePath);
                var tasks = JsonSerializer.Deserialize<System.Collections.Generic.List<TaskItem>>(json);
                if (tasks == null) return;
                foreach (var task in tasks)
                    Tasks.Add(task);
            }
            catch { }
        }

        private void LoadSampleData()
        {
            Tasks.Add(new TaskItem
            {
                Title = "Сдать лабораторную работу",
                Deadline = DateTime.Now.AddHours(3)
            });
            Tasks.Add(new TaskItem
            {
                Title = "Купить продукты",
                Deadline = DateTime.Now.AddDays(2)
            });
            Tasks.Add(new TaskItem
            {
                Title = "Просроченная задача (пример)",
                Deadline = DateTime.Now.AddHours(-5)
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
