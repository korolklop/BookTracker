
using System;
using System.Windows;
using System.Windows.Controls;
using BookTracker.Data;
using BookTracker.Models;

namespace BookTracker
{
    public partial class AddBookWindow : Window
    {
        private int? _bookId = null;
        public AddBookWindow()
        {
            InitializeComponent();

            GenreComboBox.SelectedIndex = 0;
            StatusComboBox.SelectedIndex = 0;
        }
        public AddBookWindow(Book book)
        {
            InitializeComponent();

            _bookId = book.Id;

            TitleTextBox.Text = book.Title;
            AuthorTextBox.Text = book.Author;
            YearTextBox.Text = book.Year.ToString();
            PagesTextBox.Text = book.Pages.ToString();

            foreach (ComboBoxItem item in GenreComboBox.Items)
            {
                if (item.Content.ToString() == book.Genre)
                {
                    GenreComboBox.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == book.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorTextBox.Text))
            {
                MessageBox.Show("Введите название и автора книги.");
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year) ||
                year < 1 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введите корректный год издания.");
                return;
            }

            if (!int.TryParse(PagesTextBox.Text, out int pages) ||
                pages <= 0)
            {
                MessageBox.Show("Количество страниц должно быть больше нуля.");
                return;
            }

            Book book = new Book
            {
                Title = TitleTextBox.Text.Trim(),
                Author = AuthorTextBox.Text.Trim(),
                Genre = (GenreComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Другое",
                Year = year,
                Pages = pages,
                Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Хочу прочитать",
                
            };

            using (AppDbContext db = new AppDbContext())
            {
                if (_bookId.HasValue)
                {
                    Book existingBook = db.Books.Find(_bookId.Value);

                    if (existingBook != null)
                    {
                        existingBook.Title = book.Title;
                        existingBook.Author = book.Author;
                        existingBook.Genre = book.Genre;
                        existingBook.Year = book.Year;
                        existingBook.Pages = book.Pages;
                        existingBook.Status = book.Status;
                    }
                }
                else
                {
                    db.Books.Add(book);
                    book.DateAdded = DateTime.Now;
                }

                db.SaveChanges();
            }

            MessageBox.Show(_bookId.HasValue
                ? "Книга успешно обновлена!"
                : "Книга успешно добавлена!");

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
