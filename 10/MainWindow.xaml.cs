using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using LibraryApp.Models;
using LibraryApp.ViewModels;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private Book? _dragBook;
        private Point _dragStartPos;
        private string? _lastSortColumn;
        private bool _sortAscending = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColumnHeader_Click(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is not GridViewColumnHeader header) return;
            string? column = header.Tag as string;
            if (column == null) return;

            if (_lastSortColumn == column)
                _sortAscending = !_sortAscending;
            else
            {
                _lastSortColumn = column;
                _sortAscending = true;
            }

            (DataContext as MainViewModel)?.SortBy(column, _sortAscending);
        }

        private void BooksList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPos = e.GetPosition(null);
            var item = FindAncestor<ListViewItem>((DependencyObject)e.OriginalSource);
            _dragBook = item?.DataContext as Book;
        }

        private void BooksList_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed || _dragBook == null) return;

            var pos = e.GetPosition(null);
            var diff = _dragStartPos - pos;

            if (System.Math.Abs(diff.X) < SystemParameters.MinimumHorizontalDragDistance &&
                System.Math.Abs(diff.Y) < SystemParameters.MinimumVerticalDragDistance) return;

            DragDrop.DoDragDrop((ListView)sender, _dragBook, DragDropEffects.Move);
        }

        private void BooksList_Drop(object sender, DragEventArgs e)
        {
            if (_dragBook == null) return;

            var targetItem = FindAncestor<ListViewItem>((DependencyObject)e.OriginalSource);
            var targetBook = targetItem?.DataContext as Book;

            if (targetBook != null && targetBook != _dragBook)
            {
                var vm = DataContext as MainViewModel;
                if (vm == null) return;

                int oldIdx = vm.Books.IndexOf(_dragBook);
                int newIdx = vm.Books.IndexOf(targetBook);

                if (oldIdx >= 0 && newIdx >= 0)
                    vm.Books.Move(oldIdx, newIdx);
            }

            _dragBook = null;
        }

        private static T? FindAncestor<T>(DependencyObject? current) where T : DependencyObject
        {
            while (current != null)
            {
                if (current is T target) return target;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }
    }
}
