using System.Linq;
using System;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
#nullable disable

namespace LibraryApp.Windows
{
    public partial class AuthorsWindow : Window
    {
        private LibraryContext _context;

        public AuthorsWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            _context.Authors.Include(a => a.Books).Load();
            AuthorsDataGrid.ItemsSource = _context.Authors.Local.ToObservableCollection();
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorWindow(_context);
            window.Owner = this;
            
            if (window.ShowDialog() == true)
            {
                LoadAuthors();
            }
        }

        private void EditAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem is Author selectedAuthor)
            {
                var window = new AuthorWindow(_context, selectedAuthor);
                window.Owner = this;
                
                if (window.ShowDialog() == true)
                {
                    LoadAuthors();
                }
            }
            else
            {
                MessageBox.Show("Выберите автора для редактирования.", "Информация", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem is Author selectedAuthor)
            {
                if (selectedAuthor.Books.Any())
                {
                    MessageBox.Show("Нельзя удалить автора, у которого есть книги.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = MessageBox.Show($"Удалить автора {selectedAuthor.FullName}?", 
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(selectedAuthor);
                    _context.SaveChanges();
                    LoadAuthors();
                }
            }
            else
            {
                MessageBox.Show("Выберите автора для удаления.", "Информация", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}