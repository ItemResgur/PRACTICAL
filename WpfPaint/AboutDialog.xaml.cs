using System;
using System.Windows;

namespace WpfPaint
{
    public partial class AboutDialog : Window
    {
        public AboutDialog(int strokesCount, double totalLength, int pointsCount, int uniqueColors, TimeSpan drawingTime)
        {
            InitializeComponent();
            txtStrokesCount.Text = $"Количество штрихов: {strokesCount}";
            txtTotalLength.Text = $"Общая длина штрихов: {totalLength} пкс";
            txtPointsCount.Text = $"Количество точек: {pointsCount}";
            txtUniqueColors.Text = $"Уникальных цветов: {uniqueColors}";
            txtDrawingTime.Text = $"Примерное время: {drawingTime:mm\\:ss}";
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
