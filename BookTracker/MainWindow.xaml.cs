
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookTracker.Data;
using BookTracker.Models;
using System.Linq;
using BookTracker.ViewModels;


namespace BookTracker
{
    public partial class MainWindow : Window
    {
        private MainViewModel viewModel;
        public MainWindow()
        {
            InitializeComponent();

            viewModel = new MainViewModel();
            DataContext = viewModel;

            BooksDataGrid.ItemsSource = viewModel.Books;
        }

        private void AddBookButton_Click(object sender, RoutedEventArgs e)
        {
            AddBookWindow window = new AddBookWindow();

            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                LoadBooks();
            }
        }

        private void DeleteBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                int bookId = (int)button.Tag;

                Book book = viewModel.Books.FirstOrDefault(b => b.Id == bookId);

                if (book == null)
                    return;

                MessageBoxResult result = MessageBox.Show(
                    $"Удалить книгу «{book.Title}»?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    viewModel.DeleteBook(book);
                }
            }
        }

        private void EditBookButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            int id = (int)button.Tag;

            using (AppDbContext db = new AppDbContext())
            {
                var book = db.Books.Find(id);

                if (book == null)
                    return;

                AddBookWindow window = new AddBookWindow(book);
                window.Owner = this;

                if (window.ShowDialog() == true)
                {
                    LoadBooks();
                }
            }
        }



        private void SearchTextBox_TextChanged(
            object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            FilterBooks();
        }

        private void StatusFilterComboBox_SelectionChanged(
            object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            FilterBooks();
        }


        private void FilterBooks()
        {
            if (BooksDataGrid == null ||
                SearchTextBox == null ||
                StatusFilterComboBox == null)
            {
                return;
            }

            string searchText = SearchTextBox.Text.Trim();

            using (AppDbContext db = new AppDbContext())
            {
                var books = db.Books.AsQueryable();

                // Поиск по названию и автору
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    books = books.Where(book =>
                        book.Title.Contains(searchText) ||
                        book.Author.Contains(searchText));
                }

                // Фильтрация по статусу
                // Нулевой пункт — показать все книги
                if (StatusFilterComboBox.SelectedIndex > 0)
                {
                    var selectedItem = StatusFilterComboBox.SelectedItem
                        as ComboBoxItem;

                    string selectedStatus = selectedItem?.Content.ToString();

                    if (!string.IsNullOrEmpty(selectedStatus))
                    {
                        books = books.Where(book =>
                            book.Status == selectedStatus);
                    }
                }

                BooksDataGrid.ItemsSource = books.ToList();
            }
        }


        private void StatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            MainContentGrid.Visibility = Visibility.Collapsed;
            StatisticsGrid.Visibility = Visibility.Visible;

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            viewModel.LoadStatistics();

            TotalBooksText.Text = viewModel.TotalBooks.ToString();
            ReadBooksText.Text = viewModel.ReadBooks.ToString();
            ReadingBooksText.Text = viewModel.ReadingBooks.ToString();
            TotalPagesText.Text = viewModel.TotalPages.ToString();
        }

        private void RefreshStatisticsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadStatistics();
        }

        private void LibraryButton_Click(object sender, RoutedEventArgs e)
        {
            StatisticsGrid.Visibility = Visibility.Collapsed;
            MainContentGrid.Visibility = Visibility.Visible;

            LoadBooks();
        }


        private void LoadBooks()
        {

            viewModel.LoadBooks();
        }
    }
}
