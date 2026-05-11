using System;
using System.Collections.ObjectModel;
using System.Timers;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace ServerMonitor.ViewModels
{
    public partial class ServerMonitorViewModel : ObservableObject, IDisposable
    {
        private readonly ObservableCollection<double> _cpuData = [];
        private readonly ObservableCollection<double> _ramData = [];
        private readonly System.Timers.Timer _timer;
        private readonly Random _rng = new();
        private double _cpu = 30;
        private double _ram = 60;

        [ObservableProperty]
        private double _currentCpu;

        [ObservableProperty]
        private double _currentRam;

        [ObservableProperty]
        private string _uptime = "0:00:00";

        [ObservableProperty]
        private string _toggleButtonText = "Стоп";

        private DateTime _startTime = DateTime.Now;
        private bool _isRunning = true;

        public ISeries[] CpuSeries { get; }
        public ISeries[] RamSeries { get; }

        public ServerMonitorViewModel()
        {
            // Инициализируем данными
            for (int i = 0; i < 60; i++)
            {
                _cpuData.Add(0);
                _ramData.Add(0);
            }

            CpuSeries =
            [
                new LineSeries<double>
                {
                    Values = _cpuData,
                    Name = "CPU %",
                    Fill = null,
                    GeometrySize = 0,
                    LineSmoothness = 1
                }
            ];

            RamSeries =
            [
                new LineSeries<double>
                {
                    Values = _ramData,
                    Name = "RAM %",
                    Fill = null,
                    GeometrySize = 0,
                    LineSmoothness = 1
                }
            ];

            _timer = new System.Timers.Timer(500);
            _timer.Elapsed += OnTick;
            _timer.Start();
        }

        private void OnTick(object? sender, ElapsedEventArgs e)
        {
            if (!_isRunning) return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                // Обновляем _cpu и _ram случайным блужданием
                _cpu = Math.Clamp(_cpu + (_rng.NextDouble() - 0.5) * 10, 0, 100);
                _ram = Math.Clamp(_ram + (_rng.NextDouble() - 0.5) * 5, 0, 100);

                CurrentCpu = Math.Round(_cpu, 1);
                CurrentRam = Math.Round(_ram, 1);

                // Добавляем в коллекции и удаляем старые значения
                _cpuData.Add(CurrentCpu);
                _ramData.Add(CurrentRam);

                if (_cpuData.Count > 60) _cpuData.RemoveAt(0);
                if (_ramData.Count > 60) _ramData.RemoveAt(0);

                // Обновляем Uptime
                TimeSpan elapsed = DateTime.Now - _startTime;
                Uptime = $"{(int)elapsed.TotalHours}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
            });
        }

        [RelayCommand]
        private void Toggle()
        {
            _isRunning = !_isRunning;
            ToggleButtonText = _isRunning ? "Стоп" : "Старт";
            
            // Если мы возобновляем, возможно стоит скорректировать _startTime 
            // чтобы uptime не прыгал, но обычно в таких задачах uptime это время работы "сервера", 
            // а кнопка стоп просто останавливает мониторинг/симуляцию.
        }

        public void Dispose()
        {
            _timer.Stop();
            _timer.Dispose();
        }
    }
}
