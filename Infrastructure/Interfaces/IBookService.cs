using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IBookService
{
    Task<bool> AddBookAsync(Books book);
    Task<List<Books>> GetAllBooksAsync();
    Task<bool> UpdateBookAsync(Books book);
    Task<bool> DeleteBookAsync(int id);
}
