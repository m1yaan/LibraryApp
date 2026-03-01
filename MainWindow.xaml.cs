using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Windows;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private LibraryContext _context;

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                InitializeDatabase();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании окна: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitializeDatabase()
        {
            try
            {
                _context = new LibraryContext();
                _context.Database.EnsureCreated();
                _context.Books.Include(b => b.Author).Include(b => b.Genre).Load();
                _context.Authors.Load();
                _context.Genres.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации базы данных: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                // Загрузка книг
                BooksDataGrid.ItemsSource = _context.Books.Local.ToObservableCollection();

                // Загрузка жанров для фильтра
                var genres = new System.Collections.ObjectModel.ObservableCollection<object>();
                genres.Add(new { Id = -1, Name = "Все жанры" });
                foreach (var genre in _context.Genres.Local)
                {
                    genres.Add(genre);
                }
                GenreFilterComboBox.ItemsSource = genres;
                GenreFilterComboBox.SelectedIndex = 0;
                
                // Загрузка авторов для фильтра
                var authors = new System.Collections.ObjectModel.ObservableCollection<object>();
                authors.Add(new { Id = -1, FullName = "Все авторы" });
                foreach (var author in _context.Authors.Local)
                {
                    authors.Add(author);
                }
                AuthorFilterComboBox.ItemsSource = authors;
                AuthorFilterComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в LoadData: {ex.Message}");
            }
        }

        private void SearchTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            try
            {
                if (_context != null && _context.Books != null)
                {
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в Filter_Changed: {ex.Message}");
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (_context == null || _context.Books == null)
                    return;

                var query = _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Genre)
                    .AsQueryable();

                // Поиск по названию
                if (SearchTextBox != null && !string.IsNullOrWhiteSpace(SearchTextBox.Text))
                {
                    query = query.Where(b => b.Title != null && b.Title.Contains(SearchTextBox.Text));
                }

                // Фильтр по жанру
                if (GenreFilterComboBox != null && GenreFilterComboBox.SelectedItem is Genre selectedGenre && selectedGenre != null)
                {
                    query = query.Where(b => b.GenreId == selectedGenre.Id);
                }

                // Фильтр по автору
                if (AuthorFilterComboBox != null && AuthorFilterComboBox.SelectedItem is Author selectedAuthor && selectedAuthor != null)
                {
                    query = query.Where(b => b.AuthorId == selectedAuthor.Id);
                }

                var result = query.ToList();
                if (BooksDataGrid != null)
                {
                    BooksDataGrid.ItemsSource = result;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в ApplyFilters: {ex.Message}");
            }
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SearchTextBox.Clear();
                if (GenreFilterComboBox != null)
                    GenreFilterComboBox.SelectedIndex = 0;
                if (AuthorFilterComboBox != null)
                    AuthorFilterComboBox.SelectedIndex = 0;
                
                if (_context != null && _context.Books != null)
                {
                    BooksDataGrid.ItemsSource = _context.Books.Local.ToObservableCollection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сбросе фильтров: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new BookWindow(_context);
                window.Owner = this;
                
                if (window.ShowDialog() == true)
                {
                    RefreshBooks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении книги: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BooksDataGrid.SelectedItem is Book selectedBook)
                {
                    var window = new BookWindow(_context, selectedBook);
                    window.Owner = this;
                    
                    if (window.ShowDialog() == true)
                    {
                        RefreshBooks();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите книгу для редактирования.", "Информация", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании книги: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BooksDataGrid.SelectedItem is Book selectedBook)
                {
                    var result = MessageBox.Show($"Удалить книгу '{selectedBook.Title}'?", 
                        "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    
                    if (result == MessageBoxResult.Yes)
                    {
                        _context.Books.Remove(selectedBook);
                        _context.SaveChanges();
                        RefreshBooks();
                    }
                }
                else
                {
                    MessageBox.Show("Выберите книгу для удаления.", "Информация", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении книги: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new AuthorsWindow(_context);
                window.Owner = this;
                window.ShowDialog();
                RefreshBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при управлении авторами: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var window = new GenresWindow(_context);
                window.Owner = this;
                window.ShowDialog();
                RefreshBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при управлении жанрами: {ex.Message}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshBooks()
        {
            try
            {
                _context.Books.Include(b => b.Author).Include(b => b.Genre).Load();
                BooksDataGrid.ItemsSource = _context.Books.Local.ToObservableCollection();
                ResetFilters_Click(null, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в RefreshBooks: {ex.Message}");
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}