namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;


public class BorrowingService : IBorrowingService
{
    private readonly DataContext context = new();

    public async Task<bool> AddBorrowingAsync(Borrowings borrowing)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = @"insert into Borrowings
        (MemberId, BookId, BorrowDate, ReturnDate, DueDate, Fine)
        VALUES (@MemberId, @BookId, @BorrowDate, @ReturnDate, @DueDate, @Fine)";

        var result = await connection.ExecuteAsync(sql, borrowing);

        return result > 0;
    }



    public async Task<List<Borrowings>> GetAllBorrowingsAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "SELECT * FROM Borrowings";

        var result = await connection.QueryAsync<Borrowings>(sql);

        return result.ToList();
    }


    public async Task<bool> UpdateBorrowingAsync(Borrowings borrowing)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = @"update Borrowings set 
            MemberId = @MemberId,
            BookId = @BookId,
            BorrowDate = @BorrowDate,
            ReturnDate = @ReturnDate,
            DueDate = @DueDate,
            Fine = @Fine
        WHERE BorrowingId = @BorrowingId";

        var result = await connection.ExecuteAsync(sql, borrowing);

        return result > 0;
    }


    public async Task<bool> DeleteBorrowingAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "DELETE FROM Borrowings WHERE BorrowingId = @BorrowingId";

        var result = await connection.ExecuteAsync(sql, new { BorrowingId = id });
        return result > 0;
    }
}