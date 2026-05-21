using Microsoft.Data.SqlClient;
using BookApp.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookApp.Services;

public class DatabaseService
{
    private readonly string _connectionString = "Server=localhost,1433;Database=BookShopNew;User Id=sa;Password=YourStrongPassword123;Encrypt=false;TrustServerCertificate=true;";

    // GET: получить все книги
    public async Task<List<Book>> GetBooksAsync()
    {
        var books = new List<Book>();
        
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var sql = "SELECT Id, Title, Author, Year, Rating FROM Books ORDER BY Id";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                Year = reader.GetInt32(3),
                Rating = reader.GetDecimal(4)
            });
        }
        
        return books;
    }

    // CREATE: добавить книгу
    public async Task AddBookAsync(Book book)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var sql = @"INSERT INTO Books (Title, Author, Year, Rating) 
                    VALUES (@Title, @Author, @Year, @Rating)";
        
        using var command = new SqlCommand(sql, connection);
        
        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@Year", book.Year);
        command.Parameters.AddWithValue("@Rating", book.Rating);
        
        await command.ExecuteNonQueryAsync();
    }

    // UPDATE: обновить книгу
    public async Task UpdateBookAsync(Book book)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var sql = @"UPDATE Books SET 
                    Title = @Title, 
                    Author = @Author, 
                    Year = @Year, 
                    Rating = @Rating 
                    WHERE Id = @Id";
        
        using var command = new SqlCommand(sql, connection);
        
        command.Parameters.AddWithValue("@Id", book.Id);
        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@Year", book.Year);
        command.Parameters.AddWithValue("@Rating", book.Rating);
        
        await command.ExecuteNonQueryAsync();
    }

    // DELETE: удалить книгу
    public async Task DeleteBookAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        
        var sql = "DELETE FROM Books WHERE Id = @Id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        
        await command.ExecuteNonQueryAsync();
    }
}