using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using TaskPlanner.Models;
using TaskPlanner.ViewModels;

namespace TaskPlanner.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainViewModel)DataContext;
            var dialog = new PrintDialog();
            if (dialog.ShowDialog() != true) return;

            var culture = new System.Globalization.CultureInfo("ru-RU");
            string printDate = DateTime.Now.ToString("dd MMMM yyyy, HH:mm", culture);

            var doc = new FlowDocument
            {
                PagePadding = new Thickness(40),
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 12
            };

            doc.Blocks.Add(new Paragraph(new Run("Список задач"))
            {
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4)
            });

            doc.Blocks.Add(new Paragraph(new Run($"Распечатано: {printDate}"))
            {
                FontSize = 10,
                Foreground = Brushes.Gray,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            });

            var table = new Table();
            table.Columns.Add(new TableColumn { Width = new GridLength(2.5, GridUnitType.Star) });
            table.Columns.Add(new TableColumn { Width = new GridLength(2, GridUnitType.Star) });
            table.Columns.Add(new TableColumn { Width = new GridLength(1.5, GridUnitType.Star) });
            table.Columns.Add(new TableColumn { Width = new GridLength(1, GridUnitType.Star) });

            var headerGroup = new TableRowGroup();
            var headerRow = new TableRow { Background = new SolidColorBrush(Color.FromRgb(137, 180, 250)) };
            foreach (var header in new[] { "Задача", "Дедлайн", "Осталось", "Статус" })
            {
                headerRow.Cells.Add(new TableCell(
                    new Paragraph(new Run(header))
                    {
                        FontWeight = FontWeights.Bold,
                        Padding = new Thickness(6, 5, 6, 5)
                    }));
            }
            headerGroup.Rows.Add(headerRow);
            table.RowGroups.Add(headerGroup);

            var bodyGroup = new TableRowGroup();
            int rowIndex = 0;
            foreach (TaskItem task in vm.Tasks)
            {
                var row = new TableRow
                {
                    Background = rowIndex++ % 2 == 0
                        ? Brushes.White
                        : new SolidColorBrush(Color.FromRgb(245, 245, 245))
                };

                string status = task.IsCompleted ? "Выполнено" : task.IsOverdue ? "Просрочено" : "Активна";

                Brush statusColor = task.IsCompleted ? Brushes.Green
                    : task.IsOverdue ? Brushes.Red
                    : Brushes.Black;

                row.Cells.Add(MakeCell(task.Title, null, FontWeights.SemiBold));
                row.Cells.Add(MakeCell(task.DeadlineFormatted));
                row.Cells.Add(MakeCell(task.TimeLeftFormatted));
                row.Cells.Add(MakeCell(status, statusColor));

                bodyGroup.Rows.Add(row);
            }
            table.RowGroups.Add(bodyGroup);
            doc.Blocks.Add(table);

            int total = vm.Tasks.Count;
            int done = 0;
            int overdue = 0;
            foreach (var t in vm.Tasks)
            {
                if (t.IsCompleted) done++;
                else if (t.IsOverdue) overdue++;
            }

            doc.Blocks.Add(new Paragraph(
                new Run($"\nВсего: {total}  |  Выполнено: {done}  |  Просрочено: {overdue}  |  Активных: {total - done - overdue}"))
            {
                Margin = new Thickness(0, 16, 0, 0),
                Foreground = Brushes.Gray,
                FontSize = 11
            });

            var paginator = ((IDocumentPaginatorSource)doc).DocumentPaginator;
            paginator.PageSize = new Size(dialog.PrintableAreaWidth, dialog.PrintableAreaHeight);
            dialog.PrintDocument(paginator, "Список задач");
        }

        private static TableCell MakeCell(string text, Brush? foreground = null,
            FontWeight? weight = null) =>
            new(new Paragraph(new Run(text))
            {
                Padding = new Thickness(6, 4, 6, 4),
                Foreground = foreground ?? Brushes.Black,
                FontWeight = weight ?? FontWeights.Normal
            });
    }
}
