using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FinDash.Models;
using System.Windows;
using System.Linq;

namespace FinDash.ViewModels
{
    /// <summary>
    /// The main view model of the application.
    /// </summary>
    public partial class MainViewModel : ObservableObject, IDisposable
    {
        [ObservableProperty]
        private bool _isDarkTheme;

        [ObservableProperty]
        private Asset? _selectedAsset;

        /// <summary>
        /// Gets the collection of available assets.
        /// </summary>
        public ObservableCollection<Asset> Assets { get; }

        /// <summary>
        /// Gets the view model for the price chart.
        /// </summary>
        public PriceChartViewModel PriceChartVM { get; }

        /// <summary>
        /// Gets the view model for the portfolio chart.
        /// </summary>
        public PortfolioViewModel PortfolioVM { get; }

        /// <summary>
        /// Initializes a new instance of the MainViewModel.
        /// </summary>
        public MainViewModel()
        {
            Assets = new ObservableCollection<Asset>
            {
                new Asset { Name = "Bitcoin", Symbol = "BTC", StartPrice = 65000 },
                new Asset { Name = "Ethereum", Symbol = "ETH", StartPrice = 3500 },
                new Asset { Name = "Apple", Symbol = "AAPL", StartPrice = 175 },
                new Asset { Name = "Tesla", Symbol = "TSLA", StartPrice = 180 }
            };

            PriceChartVM = new PriceChartViewModel();
            PortfolioVM = new PortfolioViewModel();

            var firstAsset = Assets.First();
            SelectedAsset = firstAsset;
            PriceChartVM.LoadAsset(firstAsset);
        }

        partial void OnSelectedAssetChanged(Asset? value)
        {
            if (value != null)
            {
                PriceChartVM.LoadAsset(value);
            }
        }

        [RelayCommand]
        private void ToggleTheme()
        {
            IsDarkTheme = !IsDarkTheme;
            // Update resource dictionary for theme
            var app = Application.Current;
            if (app != null)
            {
                var dictionary = app.Resources.MergedDictionaries.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme"));
                if (dictionary != null)
                {
                    app.Resources.MergedDictionaries.Remove(dictionary);
                }
                
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri(IsDarkTheme ? "pack://application:,,,/Themes/DarkTheme.xaml" : "pack://application:,,,/Themes/LightTheme.xaml")
                };
                app.Resources.MergedDictionaries.Add(themeDict);
            }
        }

        [RelayCommand]
        private void ExportChart(object? parameter)
        {
            if (parameter is FrameworkElement element)
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PNG Image (*.png)|*.png",
                    DefaultExt = ".png",
                    FileName = "ChartExport.png"
                };

                if (dialog.ShowDialog() == true)
                {
                    var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(
                        (int)element.ActualWidth,
                        (int)element.ActualHeight,
                        96, 96, System.Windows.Media.PixelFormats.Pbgra32);

                    rtb.Render(element);

                    var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
                    encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(rtb));

                    using var fs = System.IO.File.OpenWrite(dialog.FileName);
                    encoder.Save(fs);
                }
            }
        }

        /// <summary>
        /// Disposes resources.
        /// </summary>
        public void Dispose()
        {
            PriceChartVM.Dispose();
        }
    }
}
