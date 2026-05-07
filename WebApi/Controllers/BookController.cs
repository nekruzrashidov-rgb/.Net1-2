namespace WebApi.Controllers;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Domain.Models;
using Infrastructure.Services;


[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService = new BookService();

    [HttpGet]
    public async Task<List<Books>> GetAllBooks()
    {
        return await _bookService.GetAllBooksAsync();
    }


    [HttpPost]
    public async Task<bool> CreateBook(Books book)
    {
        return await _bookService.AddBookAsync(book);
    }

    [HttpPut("{id:int}")]
    public async Task<bool> UpdateAsync(int id, Books book)
    {
        book.BookId = id;
        return await _bookService.UpdateBookAsync(book);
    }

    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
         return await _bookService.DeleteBookAsync(id);
    }

}
