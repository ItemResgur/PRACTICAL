using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using FinDash.Models;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Timers;
using System.Windows;

namespace FinDash.ViewModels
{
    /// <summary>
    /// ViewModel for the price and volume charts.
    /// </summary>
    public partial class PriceChartViewModel : ObservableObject, IDisposable
    {
        private Asset? _currentAsset;
        private readonly ObservableCollection<DateTimePoint> _priceData = new();
        private readonly ObservableCollection<DateTimePoint> _volumeData = new();
        private readonly System.Timers.Timer _updateTimer;
        private readonly Random _rng = new();
        private DateTime _lastDate;
        private double _lastPrice;

        [ObservableProperty]
        private double _currentPrice;

        [ObservableProperty]
        private double _dailyChangePercent;

        [ObservableProperty]
        private long _todayVolume;

        /// <summary>
        /// Gets the series for the price line chart.
        /// </summary>
        public ISeries[] PriceSeries { get; }

        /// <summary>
        /// Gets the series for the volume column chart.
        /// </summary>
        public ISeries[] VolumeSeries { get; }

        /// <summary>
        /// Gets the X axes for the charts.
        /// </summary>
        public Axis[] XAxes { get; }

        /// <summary>
        /// Gets the Y axes for the charts.
        /// </summary>
        public Axis[] YAxes { get; }

        /// <summary>
        /// Initializes a new instance of the PriceChartViewModel.
        /// </summary>
        public PriceChartViewModel()
        {
            PriceSeries = new ISeries[]
            {
                new LineSeries<DateTimePoint>
                {
                    Values = _priceData,
                    Name = "Price",
                    GeometrySize = 0,
                    LineSmoothness = 1,
                    Stroke = new SolidColorPaint(SKColors.DodgerBlue) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(SKColors.DodgerBlue.WithAlpha(30))
                }
            };

            VolumeSeries = new ISeries[]
            {
                new ColumnSeries<DateTimePoint>
                {
                    Values = _volumeData,
                    Name = "Volume",
                    Fill = new SolidColorPaint(SKColors.Gray.WithAlpha(80))
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labeler = value => 
                    {
                        try { return new DateTime((long)value).ToString("dd.MM"); }
                        catch { return string.Empty; }
                    },
                    LabelsRotation = 15
                }
            };

            YAxes = new Axis[]
            {
                new Axis
                {
                    Labeler = value => value.ToString("N2"),
                    Padding = new LiveChartsCore.Drawing.Padding(10, 0)
                }
            };

            _updateTimer = new System.Timers.Timer(2000);
            _updateTimer.Elapsed += OnUpdateTimerElapsed;
        }

        /// <summary>
        /// Loads data for the specified asset.
        /// </summary>
        /// <param name="asset">The asset to load.</param>
        public void LoadAsset(Asset asset)
        {
            _currentAsset = asset;
            _updateTimer.Stop();

            var history = DataGenerator.GeneratePriceHistory(asset.StartPrice, 30, asset.Name.GetHashCode());
            
            _priceData.Clear();
            _volumeData.Clear();

            foreach (var point in history)
            {
                _priceData.Add(new DateTimePoint(point.Date, point.Price));
                _volumeData.Add(new DateTimePoint(point.Date, point.Volume));
            }

            var lastPoint = history.Last();
            var prevPoint = history.Count > 1 ? history[history.Count - 2] : lastPoint;

            _lastDate = lastPoint.Date;
            _lastPrice = lastPoint.Price;

            CurrentPrice = lastPoint.Price;
            TodayVolume = lastPoint.Volume;
            DailyChangePercent = Math.Round((lastPoint.Price - prevPoint.Price) / prevPoint.Price * 100, 2);

            _updateTimer.Start();
        }

        private void OnUpdateTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            if (_currentAsset == null) return;

            Application.Current?.Dispatcher.Invoke(() =>
            {
                double change = (_rng.NextDouble() - 0.48) * 0.03;
                _lastPrice *= (1 + change);
                _lastPrice = Math.Round(_lastPrice, 2);
                _lastDate = _lastDate.AddDays(1);

                var newVolume = _rng.Next(100_000, 5_000_000);

                _priceData.Add(new DateTimePoint(_lastDate, _lastPrice));
                _volumeData.Add(new DateTimePoint(_lastDate, newVolume));

                if (_priceData.Count > 60)
                {
                    _priceData.RemoveAt(0);
                    _volumeData.RemoveAt(0);
                }

                if (_priceData.Count >= 2)
                {
                    var prevPrice = _priceData[_priceData.Count - 2].Value ?? _lastPrice;
                    CurrentPrice = _lastPrice;
                    TodayVolume = newVolume;
                    DailyChangePercent = Math.Round((_lastPrice - prevPrice) / prevPrice * 100, 2);
                }
            });
        }

        /// <summary>
        /// Disposes resources.
        /// </summary>
        public void Dispose()
        {
            _updateTimer.Stop();
            _updateTimer.Dispose();
        }
    }
}
