using Domain.Models;

namespace Infrastructure.Interfaces;

public interface IMemberService
{
    Task<bool> AddMemberAsync(Members member);
    Task<List<Members>> GetAllMembersAsync();
    Task<bool> UpdateMemberAsync(Members member);
    Task<bool> DeleteMemberAsync(int id);
}
