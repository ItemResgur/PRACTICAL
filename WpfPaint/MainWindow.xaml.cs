using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace WpfPaint
{
    public partial class MainWindow : Window
    {
        public static readonly Guid StrokeTimeGuid = new Guid("12345678-1234-1234-1234-123456789012");
        
        private readonly Stack<Stroke> _undoStack = new();
        private readonly Stack<Stroke> _redoStack = new();
        private readonly List<Color> _recentColors = new();
        private double _zoomFactor = 1.0;

        private bool _isDrawingCustomShape = false;
        private Point _startPoint;
        private Shape? _previewShape;
        private string _currentMode = "Ink";

        public ICommand UndoCommand { get; }
        public ICommand RedoCommand { get; }
        public ICommand ResetZoomCommand { get; }

        public MainWindow()
        {
            InitializeComponent();

            UndoCommand = new RelayCommand(ExecuteUndo, CanExecuteUndo);
            RedoCommand = new RelayCommand(ExecuteRedo, CanExecuteRedo);
            ResetZoomCommand = new RelayCommand(ExecuteResetZoom);

            DataContext = this;

            ApplyDefaultAttributes();
            inkCanvas.Strokes.StrokesChanged += OnStrokesChanged;
            
            AddRecentColor(Colors.Black);
            UpdateStatusBar();
        }

        private void ApplyDefaultAttributes()
        {
            inkCanvas.DefaultDrawingAttributes = new DrawingAttributes
            {
                Color = Colors.Black,
                Width = 5,
                Height = 5,
                StylusTip = StylusTip.Ellipse
            };
        }

        private void OnModeChanged(object sender, RoutedEventArgs e)
        {
            if (sender is not RadioButton rb || inkCanvas is null) return;
            
            _currentMode = rb.Tag?.ToString() ?? "Ink";
            
            if (_currentMode == "Line" || _currentMode == "Rect" || _currentMode == "Ellipse")
            {
                inkCanvas.EditingMode = InkCanvasEditingMode.None;
            }
            else
            {
                inkCanvas.EditingMode = _currentMode switch
                {
                    "Ink" => InkCanvasEditingMode.Ink,
                    "EraseByPoint" => InkCanvasEditingMode.EraseByPoint,
                    "Select" => InkCanvasEditingMode.Select,
                    _ => InkCanvasEditingMode.Ink
                };
            }
            
            UpdateStatusBar();
        }

        private void OnHighlighterChanged(object sender, RoutedEventArgs e)
        {
            if (inkCanvas is null) return;
            
            var attrs = inkCanvas.DefaultDrawingAttributes.Clone();
            attrs.IsHighlighter = chkHighlighter.IsChecked == true;

            if (attrs.IsHighlighter)
            {
                attrs.Width = 20;
                attrs.Height = 8;
                attrs.StylusTip = StylusTip.Rectangle;
                attrs.Color = Color.FromArgb(120, attrs.Color.R, attrs.Color.G, attrs.Color.B);
            }
            else
            {
                attrs.Width = sldThickness.Value;
                attrs.Height = sldThickness.Value;
                attrs.StylusTip = StylusTip.Ellipse;
                
                if (attrs.Color.A == 120)
                {
                    attrs.Color = Color.FromRgb(attrs.Color.R, attrs.Color.G, attrs.Color.B);
                }
            }
            
            inkCanvas.DefaultDrawingAttributes = attrs;
            UpdateStatusBar();
        }

        private void OnColorChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbColor.SelectedItem is not ComboBoxItem item) return;
            
            var colorName = item.Tag?.ToString() ?? "Black";
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(colorName);
                ApplyColor(color);
            }
            catch { }
        }

        private void OnPickColor(object sender, RoutedEventArgs e)
        {
            using var dlg = new System.Windows.Forms.ColorDialog
            {
                FullOpen = true
            };
            
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var c = dlg.Color;
                var wpfColor = Color.FromRgb(c.R, c.G, c.B);
                ApplyColor(wpfColor);
            }
        }

        private void ApplyColor(Color color)
        {
            if (inkCanvas is null) return;

            var attrs = inkCanvas.DefaultDrawingAttributes.Clone();
            
            if (attrs.IsHighlighter)
            {
                attrs.Color = Color.FromArgb(120, color.R, color.G, color.B);
            }
            else
            {
                attrs.Color = color;
            }
            
            inkCanvas.DefaultDrawingAttributes = attrs;
            rectColorPreview.Fill = new SolidColorBrush(color);
            
            AddRecentColor(color);
            UpdateStatusBar();
        }

        private void AddRecentColor(Color color)
        {
            _recentColors.Remove(color);
            _recentColors.Insert(0, color);
            
            if (_recentColors.Count > 8)
                _recentColors.RemoveAt(8);
                
            RefreshRecentColorsPanel();
        }

        private void RefreshRecentColorsPanel()
        {
            if (pnlRecentColors == null) return;
            
            pnlRecentColors.Children.Clear();
            foreach (var color in _recentColors)
            {
                var rect = new Rectangle
                {
                    Width = 20,
                    Height = 20,
                    Margin = new Thickness(2),
                    Fill = new SolidColorBrush(color),
                    Cursor = Cursors.Hand,
                    ToolTip = color.ToString()
                };
                rect.MouseLeftButtonDown += (_, _) => ApplyColor(color);
                pnlRecentColors.Children.Add(rect);
            }
        }

        private void OnThicknessChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (inkCanvas is null || lblThickness is null) return;
            
            var thickness = Math.Round(e.NewValue);
            lblThickness.Content = thickness.ToString();
            
            var attrs = inkCanvas.DefaultDrawingAttributes.Clone();
            if (!attrs.IsHighlighter)
            {
                attrs.Width = thickness;
                attrs.Height = thickness;
                inkCanvas.DefaultDrawingAttributes = attrs;
            }
            
            UpdateStatusBar();
        }

        private void OnClear(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Очистить холст? Это действие необратимо.",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                inkCanvas.Strokes.Clear();
                _undoStack.Clear();
                _redoStack.Clear();
                CommandManager.InvalidateRequerySuggested();
                UpdateStatusBar();
            }
        }

        private void OnStrokesChanged(object? sender, StrokeCollectionChangedEventArgs e)
        {
            foreach (var stroke in e.Added)
            {
                _undoStack.Push(stroke);
                if (!stroke.ContainsPropertyData(StrokeTimeGuid))
                {
                    stroke.AddPropertyData(StrokeTimeGuid, DateTime.Now.Ticks);
                }
            }
            
            if (e.Added.Count > 0)
            {
                _redoStack.Clear();
                
                // Limit to 20
                if (_undoStack.Count > 20)
                {
                    var temp = _undoStack.Reverse().Skip(1).Reverse().ToArray();
                    _undoStack.Clear();
                    foreach (var s in temp) _undoStack.Push(s);
                }
            }
            
            CommandManager.InvalidateRequerySuggested();
            UpdateStatusBar();
        }

        private bool CanExecuteUndo() => _undoStack.Count > 0;
        
        private void ExecuteUndo()
        {
            if (_undoStack.Count == 0) return;
            
            var stroke = _undoStack.Pop();
            _redoStack.Push(stroke);
            
            inkCanvas.Strokes.StrokesChanged -= OnStrokesChanged;
            inkCanvas.Strokes.Remove(stroke);
            inkCanvas.Strokes.StrokesChanged += OnStrokesChanged;
            
            CommandManager.InvalidateRequerySuggested();
            UpdateStatusBar();
        }

        private bool CanExecuteRedo() => _redoStack.Count > 0;

        private void ExecuteRedo()
        {
            if (_redoStack.Count == 0) return;
            
            var stroke = _redoStack.Pop();
            _undoStack.Push(stroke);
            
            inkCanvas.Strokes.StrokesChanged -= OnStrokesChanged;
            inkCanvas.Strokes.Add(stroke);
            inkCanvas.Strokes.StrokesChanged += OnStrokesChanged;
            
            CommandManager.InvalidateRequerySuggested();
            UpdateStatusBar();
        }

        protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control)
            {
                base.OnPreviewMouseWheel(e);
                return;
            }

            if (e.Delta > 0)
                ZoomIn();
            else
                ZoomOut();

            e.Handled = true;
        }
        
        private void OnZoomInClick(object sender, RoutedEventArgs e)
        {
            ZoomIn();
        }
        
        private void OnZoomOutClick(object sender, RoutedEventArgs e)
        {
            ZoomOut();
        }

        private void ZoomIn()
        {
            _zoomFactor = Math.Min(_zoomFactor * 1.1, 5.0);
            viewBox.LayoutTransform = new ScaleTransform(_zoomFactor, _zoomFactor);
            lblZoom.Content = $"{_zoomFactor:P0}";
        }

        private void ZoomOut()
        {
            _zoomFactor = Math.Max(_zoomFactor / 1.1, 0.2);
            viewBox.LayoutTransform = new ScaleTransform(_zoomFactor, _zoomFactor);
            lblZoom.Content = $"{_zoomFactor:P0}";
        }

        private void ExecuteResetZoom()
        {
            _zoomFactor = 1.0;
            viewBox.LayoutTransform = new ScaleTransform(_zoomFactor, _zoomFactor);
            lblZoom.Content = $"{_zoomFactor:P0}";
        }

        private void OnOpenImage(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
            };

            if (dlg.ShowDialog() == true)
            {
                var bitmap = new BitmapImage(new Uri(dlg.FileName));
                bgImage.Source = bitmap;
                bgImage.Width = inkCanvas.ActualWidth;
                bgImage.Height = inkCanvas.ActualHeight;
            }
        }

        private void OnSaveImage(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog
            {
                Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg",
                FileName = "drawing"
            };

            if (dlg.ShowDialog() != true) return;

            var renderBitmap = RenderCanvas();

            BitmapEncoder encoder = dlg.FilterIndex switch
            {
                1 => new PngBitmapEncoder(),
                2 => new JpegBitmapEncoder { QualityLevel = AskJpegQuality() },
                _ => new PngBitmapEncoder()
            };

            encoder.Frames.Add(BitmapFrame.Create(renderBitmap));

            using var stream = File.OpenWrite(dlg.FileName);
            encoder.Save(stream);
            
            MessageBox.Show($"Сохранено: {dlg.FileName}", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private int AskJpegQuality()
        {
            var dlg = new QualityDialog { Owner = this };
            if (dlg.ShowDialog() == true)
            {
                return dlg.QualityLevel;
            }
            return 90;
        }

        private RenderTargetBitmap RenderCanvas()
        {
            var width = (int)inkCanvas.ActualWidth;
            var height = (int)inkCanvas.ActualHeight;
            
            if (width == 0 || height == 0)
            {
                width = 1200; height = 900;
            }

            var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            var visual = new DrawingVisual();
            using (var ctx = visual.RenderOpen())
            {
                ctx.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
            }
            
            bitmap.Render(visual);
            bitmap.Render(inkCanvas);
            
            return bitmap;
        }

        private void OnSaveStrokes(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "Ink Strokes (*.isf)|*.isf" };
            if (dlg.ShowDialog() == true)
            {
                using var stream = File.OpenWrite(dlg.FileName);
                inkCanvas.Strokes.Save(stream);
            }
        }

        private void OnLoadStrokes(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "Ink Strokes (*.isf)|*.isf" };
            if (dlg.ShowDialog() == true)
            {
                using var stream = File.OpenRead(dlg.FileName);
                var loaded = new StrokeCollection(stream);
                inkCanvas.Strokes.Add(loaded);
            }
        }

        private void OnAboutClick(object sender, RoutedEventArgs e)
        {
            int strokesCount = inkCanvas.Strokes.Count;
            double totalLength = CalcTotalLength();
            int pointsCount = inkCanvas.Strokes.Sum(s => s.StylusPoints.Count);
            int uniqueColors = inkCanvas.Strokes.Select(s => s.DrawingAttributes.Color).Distinct().Count();

            long minTicks = long.MaxValue;
            long maxTicks = long.MinValue;

            foreach (var stroke in inkCanvas.Strokes)
            {
                if (stroke.ContainsPropertyData(StrokeTimeGuid))
                {
                    if (stroke.GetPropertyData(StrokeTimeGuid) is long ticks)
                    {
                        if (ticks < minTicks) minTicks = ticks;
                        if (ticks > maxTicks) maxTicks = ticks;
                    }
                }
            }

            TimeSpan drawingTime = TimeSpan.Zero;
            if (minTicks != long.MaxValue && maxTicks >= minTicks)
            {
                drawingTime = TimeSpan.FromTicks(maxTicks - minTicks);
            }

            var aboutDlg = new AboutDialog(strokesCount, totalLength, pointsCount, uniqueColors, drawingTime)
            {
                Owner = this
            };
            aboutDlg.ShowDialog();
        }

        private double CalcTotalLength()
        {
            double total = 0;
            foreach (var stroke in inkCanvas.Strokes)
            {
                var pts = stroke.StylusPoints;
                for (int i = 1; i < pts.Count; i++)
                {
                    var dx = pts[i].X - pts[i - 1].X;
                    var dy = pts[i].Y - pts[i - 1].Y;
                    total += Math.Sqrt(dx * dx + dy * dy);
                }
            }
            return Math.Round(total);
        }

        private void UpdateStatusBar()
        {
            if (sbMode == null || sbColor == null || sbThickness == null || sbStrokes == null) return;
            
            sbMode.Text = $"Режим: {_currentMode}{(chkHighlighter.IsChecked == true ? " (Маркер)" : "")}";
            sbColor.Text = $"Цвет: {inkCanvas.DefaultDrawingAttributes.Color}";
            sbThickness.Text = $"Толщина: {inkCanvas.DefaultDrawingAttributes.Width} пкс";
            sbStrokes.Text = $"Штрихов: {inkCanvas.Strokes.Count}";
        }

        // Custom shapes drawing logic
        private void OnCanvasMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_currentMode != "Line" && _currentMode != "Rect" && _currentMode != "Ellipse") return;
            
            _isDrawingCustomShape = true;
            _startPoint = e.GetPosition(inkCanvas);
            
            var brush = new SolidColorBrush(inkCanvas.DefaultDrawingAttributes.Color);
            var thickness = inkCanvas.DefaultDrawingAttributes.Width;

            if (_currentMode == "Line")
            {
                _previewShape = new Line
                {
                    Stroke = brush,
                    StrokeThickness = thickness,
                    X1 = _startPoint.X,
                    Y1 = _startPoint.Y,
                    X2 = _startPoint.X,
                    Y2 = _startPoint.Y,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round
                };
            }
            else if (_currentMode == "Rect")
            {
                _previewShape = new Rectangle
                {
                    Stroke = brush,
                    StrokeThickness = thickness,
                    Fill = Brushes.Transparent
                };
                Canvas.SetLeft(_previewShape, _startPoint.X);
                Canvas.SetTop(_previewShape, _startPoint.Y);
            }
            else if (_currentMode == "Ellipse")
            {
                _previewShape = new Ellipse
                {
                    Stroke = brush,
                    StrokeThickness = thickness,
                    Fill = Brushes.Transparent
                };
                Canvas.SetLeft(_previewShape, _startPoint.X);
                Canvas.SetTop(_previewShape, _startPoint.Y);
            }

            if (_previewShape != null)
            {
                previewCanvas.Children.Add(_previewShape);
            }
            
            inkCanvas.CaptureMouse();
        }

        private void OnCanvasMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDrawingCustomShape || _previewShape == null) return;

            var currentPoint = e.GetPosition(inkCanvas);

            if (_previewShape is Line line)
            {
                line.X2 = currentPoint.X;
                line.Y2 = currentPoint.Y;
            }
            else if (_previewShape is Rectangle rect)
            {
                var x = Math.Min(_startPoint.X, currentPoint.X);
                var y = Math.Min(_startPoint.Y, currentPoint.Y);
                var width = Math.Max(_startPoint.X, currentPoint.X) - x;
                var height = Math.Max(_startPoint.Y, currentPoint.Y) - y;

                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                rect.Width = width;
                rect.Height = height;
            }
            else if (_previewShape is Ellipse ellipse)
            {
                var x = Math.Min(_startPoint.X, currentPoint.X);
                var y = Math.Min(_startPoint.Y, currentPoint.Y);
                var width = Math.Max(_startPoint.X, currentPoint.X) - x;
                var height = Math.Max(_startPoint.Y, currentPoint.Y) - y;

                Canvas.SetLeft(ellipse, x);
                Canvas.SetTop(ellipse, y);
                ellipse.Width = width;
                ellipse.Height = height;
            }
        }

        private void OnCanvasMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawingCustomShape) return;
            
            _isDrawingCustomShape = false;
            inkCanvas.ReleaseMouseCapture();
            previewCanvas.Children.Clear();

            var currentPoint = e.GetPosition(inkCanvas);
            
            // Add stroke to InkCanvas
            if (_currentMode == "Line")
            {
                var stroke = CreateLineStroke(_startPoint, currentPoint);
                inkCanvas.Strokes.Add(stroke);
            }
            else if (_currentMode == "Rect")
            {
                var strokes = CreateRectStrokes(_startPoint, currentPoint);
                inkCanvas.Strokes.Add(new StrokeCollection(strokes));
            }
            else if (_currentMode == "Ellipse")
            {
                var strokes = CreateEllipseStrokes(_startPoint, currentPoint);
                inkCanvas.Strokes.Add(new StrokeCollection(strokes));
            }
            
            _previewShape = null;
        }

        private Stroke CreateLineStroke(Point start, Point end)
        {
            var points = new StylusPointCollection(new[] 
            {
                new StylusPoint(start.X, start.Y),
                new StylusPoint(end.X, end.Y)
            });
            return new Stroke(points, inkCanvas.DefaultDrawingAttributes.Clone());
        }

        private IEnumerable<Stroke> CreateRectStrokes(Point a, Point b)
        {
            Point c = new(b.X, a.Y);
            Point d = new(a.X, b.Y);
            
            yield return CreateLineStroke(a, c); // top
            yield return CreateLineStroke(c, b); // right
            yield return CreateLineStroke(b, d); // bottom
            yield return CreateLineStroke(d, a); // left
        }

        private IEnumerable<Stroke> CreateEllipseStrokes(Point start, Point end)
        {
            var rect = new Rect(start, end);
            double cx = rect.X + rect.Width / 2;
            double cy = rect.Y + rect.Height / 2;
            double rx = rect.Width / 2;
            double ry = rect.Height / 2;

            int numPoints = 36;
            var points = new StylusPointCollection();
            for (int i = 0; i <= numPoints; i++)
            {
                double angle = 2 * Math.PI * i / numPoints;
                double x = cx + rx * Math.Cos(angle);
                double y = cy + ry * Math.Sin(angle);
                points.Add(new StylusPoint(x, y));
            }
            yield return new Stroke(points, inkCanvas.DefaultDrawingAttributes.Clone());
        }
    }
}
