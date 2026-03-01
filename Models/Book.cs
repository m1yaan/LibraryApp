using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int PublishYear { get; set; }
        public string ISBN { get; set; }
        public int QuantityInStock { get; set; }

        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public Author Author { get; set; }
        public Genre Genre { get; set; }

        [NotMapped]
        public string AuthorName => Author?.FullName ?? "Неизвестно";
        
        [NotMapped]
        public string GenreName => Genre?.Name ?? "Неизвестно";
    }
}