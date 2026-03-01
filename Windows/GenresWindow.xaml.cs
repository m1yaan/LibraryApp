using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
#nullable disable

namespace LibraryApp.Windows
{
    public partial class GenresWindow : Window
    {
        private LibraryContext _context;

        public GenresWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }

        private void LoadGenres()
        {
            _context.Genres.Include(g => g.Books).Load();
            GenresDataGrid.ItemsSource = _context.Genres.Local.ToObservableCollection();
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenreWindow(_context);
            window.Owner = this;
            
            if (window.ShowDialog() == true)
            {
                LoadGenres();
            }
        }

        private void EditGenre_Click(object sender, RoutedEventArgs e)
        {
            if (GenresDataGrid.SelectedItem is Genre selectedGenre)
            {
                var window = new GenreWindow(_context, selectedGenre);
                window.Owner = this;
                
                if (window.ShowDialog() == true)
                {
                    LoadGenres();
                }
            }
            else
            {
                MessageBox.Show("Выберите жанр для редактирования.", "Информация", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            if (GenresDataGrid.SelectedItem is Genre selectedGenre)
            {
                if (selectedGenre.Books.Any())
                {
                    MessageBox.Show("Нельзя удалить жанр, к которому привязаны книги.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = MessageBox.Show($"Удалить жанр '{selectedGenre.Name}'?", 
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(selectedGenre);
                    _context.SaveChanges();
                    LoadGenres();
                }
            }
            else
            {
                MessageBox.Show("Выберите жанр для удаления.", "Информация", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}