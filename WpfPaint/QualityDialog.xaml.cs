using System;
using System.Windows;

namespace WpfPaint
{
    public partial class QualityDialog : Window
    {
        public int QualityLevel { get; private set; } = 90;

        public QualityDialog()
        {
            InitializeComponent();
        }

        private void SldQuality_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (txtQuality != null)
            {
                txtQuality.Text = Math.Round(e.NewValue).ToString();
            }
        }

        private void OnOkClick(object sender, RoutedEventArgs e)
        {
            QualityLevel = (int)Math.Round(sldQuality.Value);
            DialogResult = true;
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
