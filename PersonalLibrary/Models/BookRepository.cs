using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace PersonalLibrary.Models
{
    public class BookRepository
    {
        private readonly string _connectionString = "Host=ep-dawn-paper-a4aaa46g-pooler.us-east-1.aws.neon.tech;Username=neondb_owner;Password=npg_3gSUvQaBlPh2;Database=neondb";

        public List<Book> GetAllBooks()
        {
            var list = new List<Book>();
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT id, title, author, year_published, genre, reading_status FROM books ORDER BY id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Book
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Author = reader.GetString(2),
                            YearPublished = reader.GetInt32(3),
                            Genre = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            ReadingStatus = reader.GetString(5)
                        });
                    }
                }
            }
            return list;
        }

        public void AddBook(Book book)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO books (title, author, year_published, genre, reading_status) VALUES (@t, @a, @y, @g, @s)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("t", book.Title);
                    cmd.Parameters.AddWithValue("a", book.Author);
                    cmd.Parameters.AddWithValue("y", book.YearPublished);
                    cmd.Parameters.AddWithValue("g", book.Genre);
                    cmd.Parameters.AddWithValue("s", book.ReadingStatus);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateBook(Book book)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "UPDATE books SET title=@t, author=@a, year_published=@y, genre=@g, reading_status=@s WHERE id=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("t", book.Title);
                    cmd.Parameters.AddWithValue("a", book.Author);
                    cmd.Parameters.AddWithValue("y", book.YearPublished);
                    cmd.Parameters.AddWithValue("g", book.Genre);
                    cmd.Parameters.AddWithValue("s", book.ReadingStatus);
                    cmd.Parameters.AddWithValue("id", book.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteBook(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM books WHERE id=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
