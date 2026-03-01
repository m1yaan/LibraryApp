using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
#nullable disable

namespace LibraryApp.Windows
{
    public partial class BookWindow : Window
    {
        private LibraryContext _context;
        private Book _book;

        public BookWindow(LibraryContext context, Book book = null)
        {
            InitializeComponent();
            _context = context;
            _book = book ?? new Book();

            LoadComboBoxes();
            
            if (book != null)
            {
                Title = "Редактирование книги";
                LoadBookData();
            }
            else
            {
                Title = "Добавление книги";
            }
        }

        private void LoadComboBoxes()
        {
            AuthorComboBox.ItemsSource = _context.Authors.Local.ToObservableCollection();
            GenreComboBox.ItemsSource = _context.Genres.Local.ToObservableCollection();
        }

        private void LoadBookData()
        {
            TitleTextBox.Text = _book.Title;
            AuthorComboBox.SelectedValue = _book.AuthorId;
            GenreComboBox.SelectedValue = _book.GenreId;
            YearTextBox.Text = _book.PublishYear.ToString();
            IsbnTextBox.Text = _book.ISBN;
            QuantityTextBox.Text = _book.QuantityInStock.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название книги.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (AuthorComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите автора.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (GenreComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите жанр.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1000 || year > 2100)
            {
                MessageBox.Show("Введите корректный год издания.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _book.Title = TitleTextBox.Text.Trim();
            _book.AuthorId = (int)AuthorComboBox.SelectedValue;
            _book.GenreId = (int)GenreComboBox.SelectedValue;
            _book.PublishYear = year;
            _book.ISBN = IsbnTextBox.Text.Trim();
            _book.QuantityInStock = quantity;

            if (_book.Id == 0)
            {
                _context.Books.Add(_book);
            }
            else
            {
                _context.Entry(_book).State = EntityState.Modified;
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}