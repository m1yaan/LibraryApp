using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;
using System;

namespace LibraryApp.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=LibraryDB;Trusted_Connection=True;MultipleActiveResultSets=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(a => a.Id);
                
                entity.Property(a => a.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(a => a.LastName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(a => a.Country)
                    .HasMaxLength(100);
                
                entity.Property(a => a.BirthDate)
                    .IsRequired();
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(g => g.Id);
                
                entity.Property(g => g.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(g => g.Description)
                    .HasMaxLength(500);
            });

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                
                entity.Property(b => b.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(b => b.ISBN)
                    .HasMaxLength(20);
                
                entity.Property(b => b.PublishYear)
                    .IsRequired();
                
                entity.Property(b => b.QuantityInStock)
                    .IsRequired()
                    .HasDefaultValue(0);

                entity.HasOne(b => b.Author)
                    .WithMany(a => a.Books)
                    .HasForeignKey(b => b.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(b => b.Genre)
                    .WithMany(g => g.Books)
                    .HasForeignKey(b => b.GenreId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
                new Author { Id = 2, FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" },
                new Author { Id = 3, FirstName = "Джордж", LastName = "Оруэлл", BirthDate = new DateTime(1903, 6, 25), Country = "Великобритания" }
            );

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Роман", Description = "Художественное произведение большого объема" },
                new Genre { Id = 2, Name = "Фантастика", Description = "Жанр, основанный на вымысле" },
                new Genre { Id = 3, Name = "Детектив", Description = "Жанр о расследовании преступлений" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Война и мир", AuthorId = 1, GenreId = 1, PublishYear = 1869, ISBN = "978-5-17-082578-9", QuantityInStock = 10 },
                new Book { Id = 2, Title = "Преступление и наказание", AuthorId = 2, GenreId = 1, PublishYear = 1866, ISBN = "978-5-04-088654-6", QuantityInStock = 7 },
                new Book { Id = 3, Title = "1984", AuthorId = 3, GenreId = 2, PublishYear = 1949, ISBN = "978-5-04-088654-6", QuantityInStock = 5 }
            );
        }
    }
}