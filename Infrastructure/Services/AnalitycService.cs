namespace Infrastructure.Services;

using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;    
public class AnalyticService : IAnalyticService
{
    private readonly DataContext context = new DataContext();

    public async Task<Books?> GetPopularBookAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select b.book_id as BookId,
                    b.title as Title
                    from books b
                    join borrowings br on b.book_id = br.book_id
                    group by b.book_id, b.title
                    order by count(br.borrowing_id) desc
                    limit 1";

        var result = await connection.QuerySingleOrDefaultAsync<Books>(sql);
        return result;
    }

    public async Task<Members?> GetTopMemberAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select m.member_id as MemberId,
                    m.full_name as FullName
                    from members m
                    join borrowings br on m.member_id = br.member_id
                    group by m.member_id, m.full_name
                    order by count(br.borrowing_id) desc
                    limit 1";

        return await connection.QueryFirstOrDefaultAsync<Members>(sql);
    }

    public async Task<int> GetTotalBorrowingsAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "select count(*) from borrowings";

        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<decimal> GetAverageFineAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "select avg(fine) from borrowings";
        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<List<Books>> GetBorrowedBooksAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select distinct b.book_id as BookId,
                    b.title as Title
                    from books b
                    join borrowings br on b.book_id = br.book_id
                    where br.return_date is null";

        var result = await connection.QueryAsync<Books>(sql);
        return result.ToList();
    }

    public async Task<List<Books>> GetUnavailableBooksAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select book_id as BookId,
                    title as Title
                    from books
                    where available_copies = 0";

        return (await connection.QueryAsync<Books>(sql)).ToList();
    }

    public async Task<int> GetNeverBorrowedBooksCountAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select count(*)
                    from books b
                    left join borrowings br on b.book_id = br.book_id
                    where br.book_id is null";

        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetActiveMembersCountAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = "select count(distinct member_id) from borrowings";
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<string?> GetPopularGenreAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select b.genre
                    from books b
                    join borrowings br on b.book_id = br.book_id
                    group by b.genre
                    order by count(*) desc
                    limit 1";

        return await connection.ExecuteScalarAsync<string>(sql);
    }

    public async Task<Members?> GetFirstOverdueMemberAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select m.member_id as MemberId, m.full_name as FullName
                from members m join borrowings br on m.member_id = br.member_id
                where br.return_date is null and br.due_date < current_date
                order by br.due_date desc
                limit 1";
        return await connection.QueryFirstOrDefaultAsync<Members>(sql);
    }

    public async Task<List<Members>> GetTop5MembersAsync()
    {
        using var connection = context.GetConnection();
        connection.Open();

        var sql = @"select m.member_id as MemberId, m.full_name as FullName
                    from members m
                    join borrowings br on m.member_id = br.member_id
                    group by m.member_id, m.full_name
                    order by count(br.borrowing_id) desc
                    limit 5";
        return (await connection.QueryAsync<Members>(sql)).ToList();
    }

    public Task<List<Books>> GetBooksBorrowedMoreThan5Async()
    {
        throw new NotImplementedException();
    }

    public Task<decimal> GetTotalFinesAsync()
    {
        throw new NotImplementedException();
    }

    public Task<int> GetOverdueCountAsync()
    {
        throw new NotImplementedException();
    }

    public Task<List<Members>> GetMembersWithFineAsync()
    {
        throw new NotImplementedException();
    }
}