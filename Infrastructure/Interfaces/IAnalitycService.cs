using Domain.Models;
namespace Infrastructure.Interfaces;

public interface IAnalyticService
{

    Task<Books?> GetPopularBookAsync();
    Task<Members?> GetTopMemberAsync();
    Task<int> GetTotalBorrowingsAsync();
    Task<decimal> GetAverageFineAsync();
    Task<List<Books>> GetBorrowedBooksAsync();
    Task<List<Books>> GetUnavailableBooksAsync();
    Task<int> GetNeverBorrowedBooksCountAsync();
    Task<int> GetActiveMembersCountAsync();
    Task<string?> GetPopularGenreAsync();
    Task<Members?> GetFirstOverdueMemberAsync();
    Task<List<Members>> GetTop5MembersAsync();
    Task<List<Books>> GetBooksBorrowedMoreThan5Async();
    Task<decimal> GetTotalFinesAsync();
    Task<int> GetOverdueCountAsync();
    Task<List<Members>> GetMembersWithFineAsync();
}


