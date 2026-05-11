using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace FinDash.ViewModels
{
    /// <summary>
    /// ViewModel for the portfolio distribution pie chart.
    /// </summary>
    public partial class PortfolioViewModel : ObservableObject
    {
        /// <summary>
        /// Gets the series for the pie chart.
        /// </summary>
        public ISeries[] PortfolioSeries { get; }

        /// <summary>
        /// Initializes a new instance of the PortfolioViewModel.
        /// </summary>
        public PortfolioViewModel()
        {
            PortfolioSeries = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { 40 }, Name = "BTC", Fill = new SolidColorPaint(SKColors.Orange) },
                new PieSeries<double> { Values = new double[] { 30 }, Name = "ETH", Fill = new SolidColorPaint(SKColors.Blue) },
                new PieSeries<double> { Values = new double[] { 20 }, Name = "AAPL", Fill = new SolidColorPaint(SKColors.DarkGray) },
                new PieSeries<double> { Values = new double[] { 10 }, Name = "TSLA", Fill = new SolidColorPaint(SKColors.Silver) }
            };
        }
    }
}
