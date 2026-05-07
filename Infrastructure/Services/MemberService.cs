namespace Infrastructure.Services;
using Dapper;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Interfaces;

public class MemberService : IMemberService
{
    private readonly DataContext context = new();

    public async Task<bool> AddMemberAsync(Members member)
    {
        using var connection = context.GetConnection();

        await connection.OpenAsync();

        if (string.IsNullOrWhiteSpace(member.FullName) || string.IsNullOrWhiteSpace(member.Email))
        {
        return false;
        }

        var existingMember = await connection.QueryFirstOrDefaultAsync<Members>(
        "SELECT * FROM Members WHERE Email = @Email", new { member.Email });

        if (existingMember != null)
        {
            return false;
        }

        const string query = @"insert into Members (FullName, Phone, Email, MembershipDate)
        VALUES (@FullName, @Phone, @Email, @MembershipDate)";

        await connection.ExecuteAsync(query, member);

        return true;
    }


    public async Task<bool> DeleteMemberAsync(int id)
    {
        using var connection = context.GetConnection();
        connection.Open();

        const string sql = "delete from Members where MemberId = @MemberId";
        await connection.ExecuteAsync(sql, new { MemberId = id });
        return true;
    }

    public async Task<List<Members>> GetAllMembersAsync()
    {
        using var connection = context.GetConnection();

        await connection.OpenAsync();

        const string sql = "SELECT * FROM Members";

        var result = await connection.QueryAsync<Members>(sql);

        return result.ToList();
    }

    public async Task<bool> UpdateMemberAsync(Members member)
    {
        using var connection = context.GetConnection();
        connection.Open();

        if(string.IsNullOrWhiteSpace(member.FullName) || string.IsNullOrEmpty(member.Email))
        {
            System.Console.WriteLine("FullName and Email cannot be empty.");
            return false;
        }

        var sql = "update Members set FullName=@FullName, Phone=@Phone, Email=@Email, MembershipDate=@MembershipDate where MemberId=@MemberId";
        var res = await connection.ExecuteAsync(sql, member);
        
        if (res == 0)
        {
            Console.WriteLine("Member with given Id not found.");
            return false;
        }

        System.Console.WriteLine("Successfully updated the member.");
        return true;
    }
}
