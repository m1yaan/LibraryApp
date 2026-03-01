using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
#nullable disable

namespace LibraryApp.Windows
{
    public partial class AuthorWindow : Window
    {
        private LibraryContext _context;
        private Author _author;

        public AuthorWindow(LibraryContext context, Author author = null)
        {
            InitializeComponent();
            _context = context;
            _author = author ?? new Author();

            if (author != null)
            {
                Title = "Редактирование автора";
                LoadAuthorData();
            }
            else
            {
                Title = "Добавление автора";
                BirthDatePicker.SelectedDate = System.DateTime.Now.AddYears(-30);
            }
        }

        private void LoadAuthorData()
        {
            FirstNameTextBox.Text = _author.FirstName;
            LastNameTextBox.Text = _author.LastName;
            BirthDatePicker.SelectedDate = _author.BirthDate;
            CountryTextBox.Text = _author.Country;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Введите имя автора.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию автора.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!BirthDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату рождения.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            _author.FirstName = FirstNameTextBox.Text.Trim();
            _author.LastName = LastNameTextBox.Text.Trim();
            _author.BirthDate = BirthDatePicker.SelectedDate.Value;
            _author.Country = CountryTextBox.Text.Trim();

            if (_author.Id == 0)
            {
                _context.Authors.Add(_author);
            }
            else
            {
                _context.Entry(_author).State = EntityState.Modified;
            }

            _context.SaveChanges();
            DialogResult = true;
            Close();
        }
    }
}