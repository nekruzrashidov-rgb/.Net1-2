using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Dapper;


namespace Infrastructure.Services;

public class BookService : IBookService
{
    private readonly DataContext context = new();

    public async Task<bool> AddBookAsync(Books book)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if(string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrEmpty(book.Genre))
        {
            System.Console.WriteLine("Title and Genre cannot be empty.");
            return false;
        }

        const string query = "insert into Books (Title, Genre, PublicationYear, AvailableCopies, TotalCopies) VALUES (@Title, @Genre, @PublicationYear, @AvailableCopies, @TotalCopies)";
        var existingBook = connection.QueryFirstOrDefault<Books>("SELECT * FROM Books WHERE Title = @Title", new { book.Title });

        if (existingBook != null)
        {
            System.Console.WriteLine("A book with the same title already exists.");
            return false;
        }

        connection.Execute(query, new { book.Title, book.Genre, book.PublicationYear, book.AvailableCopies, book.TotalCopies });
        return true;
    }


    public async Task<bool> DeleteBookAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "delete from Books where BookId = @BookId";
        await connection.ExecuteAsync(sql, new { BookId = id });
        return true;
    }

    public async Task<List<Books>> GetAllBooksAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "select * from Books";
        return (await connection.QueryAsync<Books>(sql)).ToList();
    }


    public async Task<bool> UpdateBookAsync(Books book)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if(string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrEmpty(book.Genre))
        {
            System.Console.WriteLine("Title, and Genre cannot be empty.");
            return false;
        }

        var sql = "update Books set Title=@Title, Genre=@Genre, PublicationYear=@PublicationYear, AvailableCopies=@AvailableCopies, TotalCopies=@TotalCopies where BookId=@BookId";
        var res = await connection.ExecuteAsync(sql, book);
        
        if (res == 0)
        {
            Console.WriteLine("Book with given Id not found.");
            return false;
        }

        System.Console.WriteLine("Successfully updated the book.");
        return true;
    }

}
