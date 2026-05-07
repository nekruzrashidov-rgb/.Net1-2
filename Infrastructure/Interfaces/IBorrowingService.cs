namespace Infrastructure.Interfaces;
using Domain.Models;
public interface IBorrowingService
{
    Task<bool> AddBorrowingAsync(Borrowings borrowing);
    Task<List<Borrowings>> GetAllBorrowingsAsync();
    Task<bool> UpdateBorrowingAsync(Borrowings borrowing);
    Task<bool> DeleteBorrowingAsync(int id);
}
