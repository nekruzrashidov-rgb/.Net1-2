namespace WebApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Infrastructure.Services;
using Domain.Models;


[ApiController]
[Route("api/members")]
public class MemberController : ControllerBase
{
    private readonly MemberService _memberService = new MemberService();
    [HttpGet]
    public async Task<List<Members>> GetAllMembers()
    {
        return await _memberService.GetAllMembersAsync();
    }
    [HttpPost]
    public async Task<bool> CreateMember(Members member)
    {
        return await _memberService.AddMemberAsync(member);
    }
    [HttpPut("{id:int}")]
    
    public async Task<bool> UpdateAsync(int id, Members member)
    {
        member.MemberId = id;
        return await _memberService.UpdateMemberAsync(member);
    }


    [HttpDelete("{id:int}")]
    public async Task<bool> DeleteAsync(int id)
    {
         return await _memberService.DeleteMemberAsync(id);
    }
}
