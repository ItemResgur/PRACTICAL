using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using LibraryApp.Models;

namespace LibraryApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ICollectionView _booksView;

        private Book? _selectedBook;
        private string _newTitle = string.Empty;
        private string _newAuthor = string.Empty;
        private int _newYear;
        private string _newGenre = string.Empty;
        private string _newIsbn = string.Empty;
        private int _newRating;
        private bool _newIsRead;
        private string _searchText = string.Empty;

        public ObservableCollection<Book> Books { get; } = new();
        public ICollectionView BooksView => _booksView;

        public MainViewModel()
        {
            _booksView = CollectionViewSource.GetDefaultView(Books);
            _booksView.Filter = FilterBook;

            Books.CollectionChanged += (_, _) => OnPropertyChanged(nameof(GenreStatistics));

            LoadSampleData();

            AddBookCommand = new RelayCommand(_ => AddBook(), _ => CanModify());
            RemoveBookCommand = new RelayCommand(_ => RemoveBook(), _ => SelectedBook != null);
            EditBookCommand = new RelayCommand(_ => EditBook(), _ => SelectedBook != null && CanModify());
            ClearFieldsCommand = new RelayCommand(_ => ClearFields());
            SaveJsonCommand = new RelayCommand(_ => SaveToJson());
            LoadJsonCommand = new RelayCommand(_ => LoadFromJson());
            ExportTextCommand = new RelayCommand(_ => ExportToText());
            ToggleGroupCommand = new RelayCommand(_ => ToggleGroup());
        }

        public Book? SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged(nameof(SelectedBook));
                if (_selectedBook != null)
                {
                    NewTitle = _selectedBook.Title;
                    NewAuthor = _selectedBook.Author;
                    NewYear = _selectedBook.Year;
                    NewGenre = _selectedBook.Genre;
                    NewIsbn = _selectedBook.ISBN;
                    NewRating = _selectedBook.Rating;
                    NewIsRead = _selectedBook.IsRead;
                }
            }
        }

        public string NewTitle
        {
            get => _newTitle;
            set { _newTitle = value; OnPropertyChanged(nameof(NewTitle)); }
        }

        public string NewAuthor
        {
            get => _newAuthor;
            set { _newAuthor = value; OnPropertyChanged(nameof(NewAuthor)); }
        }

        public int NewYear
        {
            get => _newYear;
            set { _newYear = value; OnPropertyChanged(nameof(NewYear)); }
        }

        public string NewGenre
        {
            get => _newGenre;
            set { _newGenre = value; OnPropertyChanged(nameof(NewGenre)); }
        }

        public string NewIsbn
        {
            get => _newIsbn;
            set { _newIsbn = value; OnPropertyChanged(nameof(NewIsbn)); }
        }

        public int NewRating
        {
            get => _newRating;
            set { _newRating = value; OnPropertyChanged(nameof(NewRating)); }
        }

        public bool NewIsRead
        {
            get => _newIsRead;
            set { _newIsRead = value; OnPropertyChanged(nameof(NewIsRead)); }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                _booksView.Refresh();
            }
        }

        public string GenreStatistics
        {
            get
            {
                if (Books.Count == 0) return "Нет книг";
                var stats = Books
                    .GroupBy(b => string.IsNullOrWhiteSpace(b.Genre) ? "Без жанра" : b.Genre)
                    .OrderByDescending(g => g.Count())
                    .Select(g => $"{g.Key}: {g.Count()}");
                return string.Join("  |  ", stats);
            }
        }

        public bool IsGrouped => _booksView.GroupDescriptions.Count > 0;

        public ICommand AddBookCommand { get; }
        public ICommand RemoveBookCommand { get; }
        public ICommand EditBookCommand { get; }
        public ICommand ClearFieldsCommand { get; }
        public ICommand SaveJsonCommand { get; }
        public ICommand LoadJsonCommand { get; }
        public ICommand ExportTextCommand { get; }
        public ICommand ToggleGroupCommand { get; }

        private bool FilterBook(object obj)
        {
            if (obj is not Book book) return false;
            if (string.IsNullOrWhiteSpace(SearchText)) return true;
            return book.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                || book.Author.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                || book.Genre.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                || book.ISBN.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
        }

        private bool CanModify() =>
            !string.IsNullOrWhiteSpace(NewTitle) &&
            !string.IsNullOrWhiteSpace(NewAuthor) &&
            NewYear > 0;

        private void AddBook()
        {
            Books.Add(new Book
            {
                Title = NewTitle,
                Author = NewAuthor,
                Year = NewYear,
                Genre = NewGenre,
                ISBN = NewIsbn,
                Rating = NewRating,
                IsRead = NewIsRead
            });
            ClearFields();
            MessageBox.Show("Книга добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RemoveBook()
        {
            if (SelectedBook == null) return;
            var answer = MessageBox.Show($"Удалить книгу '{SelectedBook.Title}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (answer == MessageBoxResult.Yes)
            {
                Books.Remove(SelectedBook);
                ClearFields();
            }
        }

        private void EditBook()
        {
            if (SelectedBook == null) return;
            SelectedBook.Title = NewTitle;
            SelectedBook.Author = NewAuthor;
            SelectedBook.Year = NewYear;
            SelectedBook.Genre = NewGenre;
            SelectedBook.ISBN = NewIsbn;
            SelectedBook.Rating = NewRating;
            SelectedBook.IsRead = NewIsRead;
            _booksView.Refresh();
            OnPropertyChanged(nameof(GenreStatistics));
            MessageBox.Show("Книга обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearFields()
        {
            NewTitle = string.Empty;
            NewAuthor = string.Empty;
            NewYear = 0;
            NewGenre = string.Empty;
            NewIsbn = string.Empty;
            NewRating = 0;
            NewIsRead = false;
            _selectedBook = null;
            OnPropertyChanged(nameof(SelectedBook));
        }

        public void SortBy(string column, bool ascending)
        {
            _booksView.SortDescriptions.Clear();
            _booksView.SortDescriptions.Add(new SortDescription(column,
                ascending ? ListSortDirection.Ascending : ListSortDirection.Descending));
        }

        private void ToggleGroup()
        {
            if (_booksView.GroupDescriptions.Count > 0)
                _booksView.GroupDescriptions.Clear();
            else
                _booksView.GroupDescriptions.Add(new PropertyGroupDescription("Genre"));
            OnPropertyChanged(nameof(IsGrouped));
        }

        private void SaveToJson()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library.json");
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Books.ToList(), options);
                File.WriteAllText(path, json);
                MessageBox.Show($"Сохранено в:\n{path}", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFromJson()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library.json");
                if (!File.Exists(path))
                {
                    MessageBox.Show("Файл library.json не найден!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                string json = File.ReadAllText(path);
                var books = JsonSerializer.Deserialize<List<Book>>(json);
                if (books == null) return;
                Books.Clear();
                foreach (var book in books)
                    Books.Add(book);
                MessageBox.Show($"Загружено {books.Count} книг.", "Загрузка", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToText()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "library_export.txt");
                using var writer = new StreamWriter(path);
                writer.WriteLine("СПИСОК КНИГ БИБЛИОТЕКИ");
                writer.WriteLine(new string('=', 80));
                writer.WriteLine($"{"Название",-28} {"Автор",-22} {"Год",-6} {"Жанр",-14} {"ISBN",-16} {"Рейтинг",-8} Прочитана");
                writer.WriteLine(new string('-', 80));
                foreach (var book in Books)
                    writer.WriteLine($"{book.Title,-28} {book.Author,-22} {book.Year,-6} {book.Genre,-14} {book.ISBN,-16} {book.RatingStars,-8} {book.IsReadText}");
                writer.WriteLine();
                writer.WriteLine($"Всего книг: {Books.Count}  |  Прочитано: {Books.Count(b => b.IsRead)}  |  Не прочитано: {Books.Count(b => !b.IsRead)}");
                writer.WriteLine();
                writer.WriteLine("Статистика по жанрам:");
                foreach (var g in Books.GroupBy(b => b.Genre).OrderByDescending(g => g.Count()))
                    writer.WriteLine($"  {g.Key}: {g.Count()} книг(и)");
                MessageBox.Show($"Экспорт сохранён в:\n{path}", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadSampleData()
        {
            Books.Add(new Book { Title = "Война и мир", Author = "Лев Толстой", Year = 1869, Genre = "Роман", ISBN = "978-5-389-06256-5", Rating = 5, IsRead = true });
            Books.Add(new Book { Title = "Преступление и наказание", Author = "Ф. Достоевский", Year = 1866, Genre = "Роман", ISBN = "978-5-389-01935-4", Rating = 5, IsRead = true });
            Books.Add(new Book { Title = "Мастер и Маргарита", Author = "М. Булгаков", Year = 1967, Genre = "Фантастика", ISBN = "978-5-17-090326-4", Rating = 5, IsRead = false });
            Books.Add(new Book { Title = "1984", Author = "Джордж Оруэлл", Year = 1949, Genre = "Антиутопия", ISBN = "978-5-17-059492-9", Rating = 4, IsRead = true });
            Books.Add(new Book { Title = "Гарри Поттер", Author = "Дж. К. Роулинг", Year = 1997, Genre = "Фэнтези", ISBN = "978-5-389-07435-3", Rating = 4, IsRead = false });
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
