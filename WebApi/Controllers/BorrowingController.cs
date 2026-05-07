namespace WebApi.Controllers;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Domain.Models;
using Infrastructure.Services;


[ApiController]
[Route("api/borrowings")]

public class BorrowingController
{
    private readonly IBorrowingService _borrowingService = new BorrowingService(); 

    [HttpGet]
    public async Task<List<Borrowings>> GetAllBorrowings()
    {
        return await _borrowingService.GetAllBorrowingsAsync();
    }

    [HttpPost]
    public async Task<bool> AddBorrowing(Borrowings borrowing)
    {
        return await _borrowingService.AddBorrowingAsync(borrowing);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, Borrowings borrowing)
    {
        borrowing.BorrowingId = id;
        return await _borrowingService.UpdateBorrowingAsync(borrowing);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _borrowingService.DeleteBorrowingAsync(id);
    }

}
