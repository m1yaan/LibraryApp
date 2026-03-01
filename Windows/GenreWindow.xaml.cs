using System;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
#nullable disable

namespace LibraryApp.Windows
{
    public partial class GenreWindow : Window
    {
        private LibraryContext _context;
        private Genre _genre;

        public GenreWindow(LibraryContext context, Genre genre = null)
        {
            InitializeComponent();
            _context = context;
            _genre = genre ?? new Genre();

            if (genre != null)
            {
                Title = "Редактирование жанра";
                LoadGenreData();
            }
            else
            {
                Title = "Добавление жанра";
            }
        }

        private void LoadGenreData()
        {
            NameTextBox.Text = _genre.Name;
            DescriptionTextBox.Text = _genre.Description;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название жанра.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _genre.Name = NameTextBox.Text.Trim();
            _genre.Description = DescriptionTextBox.Text.Trim();

            if (_genre.Id == 0)
            {
                _context.Genres.Add(_genre);
            }
            else
            {
                _context.Entry(_genre).State = EntityState.Modified;
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}