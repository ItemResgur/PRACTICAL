using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.Win32;

namespace TextEditor
{
    public partial class MainWindow : Window
    {
        private bool suppressSelectionEvent = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadFonts();
            LoadSizes();
            LoadColors();
        }

        private void LoadFonts()
        {
            string[] fonts = {
                "Arial", "Times New Roman", "Calibri", "Verdana",
                "Tahoma", "Georgia", "Courier New", "Comic Sans MS",
                "Trebuchet MS", "Segoe UI"
            };

            foreach (string font in fonts)
                FontComboBox.Items.Add(font);

            FontComboBox.SelectedItem = "Calibri";
        }

        private void LoadSizes()
        {
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 24, 28, 32, 36, 48, 72 };
            foreach (int size in sizes)
                SizeComboBox.Items.Add(size);

            SizeComboBox.SelectedItem = 14;
        }

        private void LoadColors()
        {
            ColorComboBox.Items.Add(new ColorItem("Чёрный", Colors.Black));
            ColorComboBox.Items.Add(new ColorItem("Красный", Colors.Red));
            ColorComboBox.Items.Add(new ColorItem("Синий", Colors.Blue));
            ColorComboBox.Items.Add(new ColorItem("Зелёный", Colors.Green));
            ColorComboBox.Items.Add(new ColorItem("Оранжевый", Colors.Orange));
            ColorComboBox.Items.Add(new ColorItem("Фиолетовый", Colors.Purple));
            ColorComboBox.Items.Add(new ColorItem("Серый", Colors.Gray));

            ColorComboBox.DisplayMemberPath = "Name";
            ColorComboBox.SelectedIndex = 0;
        }

        private void FontComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontComboBox.SelectedItem is string fontName && EditorBox != null)
            {
                ApplyToSelection(p => p.FontFamily = new FontFamily(fontName));
                EditorBox.Focus();
            }
        }

        private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SizeComboBox.SelectedItem is int size && EditorBox != null)
            {
                ApplyToSelection(p => p.FontSize = size);
                EditorBox.Focus();
            }
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ColorItem item && EditorBox != null)
            {
                ApplyToSelection(p => p.Foreground = new SolidColorBrush(item.Color));
                EditorBox.Focus();
            }
        }

        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            bool isBold = BoldButton.IsChecked == true;
            ApplyToSelection(p => p.FontWeight = isBold ? FontWeights.Bold : FontWeights.Normal);
            EditorBox.Focus();
        }

        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            bool isItalic = ItalicButton.IsChecked == true;
            ApplyToSelection(p => p.FontStyle = isItalic ? FontStyles.Italic : FontStyles.Normal);
            EditorBox.Focus();
        }

        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            bool isUnderline = UnderlineButton.IsChecked == true;
            ApplyToSelection(p => p.TextDecorations = isUnderline ? TextDecorations.Underline : null);
            EditorBox.Focus();
        }

        private void AlignLeft_Click(object sender, RoutedEventArgs e)
        {
            ApplyToSelection(p => p.TextAlignment = TextAlignment.Left);
            EditorBox.Focus();
        }

        private void AlignCenter_Click(object sender, RoutedEventArgs e)
        {
            ApplyToSelection(p => p.TextAlignment = TextAlignment.Center);
            EditorBox.Focus();
        }

        private void AlignRight_Click(object sender, RoutedEventArgs e)
        {
            ApplyToSelection(p => p.TextAlignment = TextAlignment.Right);
            EditorBox.Focus();
        }

        private void ApplyToSelection(Action<TextRange> applyAction)
        {
            TextSelection selection = EditorBox.Selection;
            if (!selection.IsEmpty)
                applyAction(selection);
        }

        private void ApplyToSelection(Action<dynamic> applyAction)
        {
            TextSelection selection = EditorBox.Selection;
            if (!selection.IsEmpty)
                applyAction(selection);
        }

        private void EditorBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (suppressSelectionEvent) return;

            UpdateCharCount();
        }

        private void UpdateCharCount()
        {
            var text = new TextRange(EditorBox.Document.ContentStart, EditorBox.Document.ContentEnd).Text;
            int charCount = text.Replace("\r", "").Replace("\n", "").Length;
            CharCountBlock.Text = $"Символов: {charCount}";
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Открыть файл"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string text = File.ReadAllText(dialog.FileName);
                    EditorBox.Document.Blocks.Clear();
                    EditorBox.Document.Blocks.Add(new Paragraph(new Run(text)));
                    StatusBlock.Text = $"Открыт: {Path.GetFileName(dialog.FileName)}";
                    UpdateCharCount();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открытия: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Сохранить файл",
                DefaultExt = "txt"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string text = new TextRange(EditorBox.Document.ContentStart, EditorBox.Document.ContentEnd).Text;
                    File.WriteAllText(dialog.FileName, text);
                    StatusBlock.Text = $"Сохранён: {Path.GetFileName(dialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            string currentText = new TextRange(EditorBox.Document.ContentStart, EditorBox.Document.ContentEnd).Text.Trim();
            if (string.IsNullOrEmpty(currentText)) return;

            var answer = MessageBox.Show("Очистить весь текст?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (answer == MessageBoxResult.Yes)
            {
                EditorBox.Document.Blocks.Clear();
                StatusBlock.Text = "Готово";
                UpdateCharCount();
            }
        }
    }

    public class ColorItem
    {
        public string Name { get; }
        public Color Color { get; }

        public ColorItem(string name, Color color)
        {
            Name = name;
            Color = color;
        }
    }
}
