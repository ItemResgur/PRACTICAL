using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TaskPlanner.Converters
{
    public class DeadlineColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isOverdue && isOverdue)
                return new SolidColorBrush(Color.FromRgb(243, 139, 168));
            return new SolidColorBrush(Color.FromRgb(166, 227, 161));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class CompletedOpacityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool isCompleted && isCompleted ? 0.45 : 1.0;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
