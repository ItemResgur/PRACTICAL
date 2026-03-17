using System;
using System.ComponentModel;

namespace LibraryApp.Models
{
    public class Book : INotifyPropertyChanged
    {
        private string _title = string.Empty;
        private string _author = string.Empty;
        private int _year;
        private string _genre = string.Empty;
        private string _isbn = string.Empty;
        private bool _isRead;
        private int _rating;

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(nameof(Title)); }
        }

        public string Author
        {
            get => _author;
            set { _author = value; OnPropertyChanged(nameof(Author)); }
        }

        public int Year
        {
            get => _year;
            set { _year = value; OnPropertyChanged(nameof(Year)); }
        }

        public string Genre
        {
            get => _genre;
            set { _genre = value; OnPropertyChanged(nameof(Genre)); }
        }

        public string ISBN
        {
            get => _isbn;
            set { _isbn = value; OnPropertyChanged(nameof(ISBN)); }
        }

        public bool IsRead
        {
            get => _isRead;
            set { _isRead = value; OnPropertyChanged(nameof(IsRead)); OnPropertyChanged(nameof(IsReadText)); }
        }

        public string IsReadText => _isRead ? "✓" : "—";

        public int Rating
        {
            get => _rating;
            set { _rating = Math.Clamp(value, 0, 5); OnPropertyChanged(nameof(Rating)); OnPropertyChanged(nameof(RatingStars)); }
        }

        public string RatingStars => new string('★', Rating) + new string('☆', 5 - Rating);

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
