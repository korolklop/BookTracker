
using System.Collections.ObjectModel;
using System.Linq;
using BookTracker.Data;
using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private ObservableCollection<Book> books;
        private string searchText;
        private string selectedStatus;
        private int totalBooks;
        private int readBooks;
        private int readingBooks;
        private int totalPages;

        public ObservableCollection<Book> Books
        {
            get { return books; }
            set
            {
                books = value;
                OnPropertyChanged();
            }
        }
        public int TotalBooks
        {
            get { return totalBooks; }
            set
            {
                totalBooks = value;
                OnPropertyChanged();
            }
        }

        public int ReadBooks
        {
            get { return readBooks; }
            set
            {
                readBooks = value;
                OnPropertyChanged();
            }
        }

        public int ReadingBooks
        {
            get { return readingBooks; }
            set
            {
                readingBooks = value;
                OnPropertyChanged();
            }
        }

        public int TotalPages
        {
            get { return totalPages; }
            set
            {
                totalPages = value;
                OnPropertyChanged();
            }
        }
        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public string SelectedStatus
        {
            get { return selectedStatus; }
            set
            {
                selectedStatus = value;
                OnPropertyChanged();
                FilterBooks();
            }
        }

        public MainViewModel()
        {
            Books = new ObservableCollection<Book>();
            searchText = "";
            selectedStatus = "Все статусы";

            LoadBooks();
            LoadStatistics();
        }

        public void LoadBooks()
        {
            using (AppDbContext db = new AppDbContext())
            {
                var allBooks = db.Books.ToList();

                Books.Clear();

                foreach (Book book in allBooks)
                {
                    Books.Add(book);
                }
            }
        }
        

        private void FilterBooks()
        {
            using (AppDbContext db = new AppDbContext())
            {
                var filteredBooks = db.Books.AsQueryable();

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    filteredBooks = filteredBooks.Where(book =>
                        book.Title.Contains(SearchText) ||
                        book.Author.Contains(SearchText));
                }

                if (!string.IsNullOrEmpty(SelectedStatus) &&
                    SelectedStatus != "Все статусы")
                {
                    filteredBooks = filteredBooks.Where(book =>
                        book.Status == SelectedStatus);
                }

                var result = filteredBooks.ToList();

                Books.Clear();

                foreach (Book book in result)
                {
                    Books.Add(book);
                }
            }
        }
        public void DeleteBook(Book book)
        {
            if (book == null)
                return;

            using (AppDbContext db = new AppDbContext())
            {
                var bookToDelete = db.Books.Find(book.Id);

                if (bookToDelete != null)
                {
                    db.Books.Remove(bookToDelete);
                    db.SaveChanges();
                }
            }

            Books.Remove(book);
            LoadStatistics();
        }
        public void LoadStatistics()
        {
            using (AppDbContext db = new AppDbContext())
            {
                var books = db.Books.ToList();

                TotalBooks = books.Count;

                ReadBooks = books.Count(b => b.Status == "Прочитано");

                ReadingBooks = books.Count(b => b.Status == "Читаю");

                TotalPages = books
                    .Where(b => b.Status == "Прочитано")
                    .Sum(b => b.Pages);
            }
        }
    }
}
