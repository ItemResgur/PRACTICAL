using System.Collections.Generic;
using System.Windows;

namespace OrderCalculator
{
    public partial class DetailsWindow : Window
    {
        public DetailsWindow(List<string> items)
        {
            InitializeComponent();
            DetailsListBox.ItemsSource = items;
        }
    }
}
