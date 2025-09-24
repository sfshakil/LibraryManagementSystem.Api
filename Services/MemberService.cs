using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _repo;
    public MemberService(IMemberRepository repo) { _repo = repo; }

    public async Task<Member> CreateAsync(Member member)
    {
        await _repo.AddAsync(member);
        return member;
    }

    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task<IEnumerable<Member>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Member?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public async Task UpdateAsync(int id, Member member)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException("Member not found");
        existing.FullName = member.FullName;
        existing.Email = member.Email;
        existing.Phone = member.Phone;
        existing.IsActive = member.IsActive;
        await _repo.UpdateAsync(existing);
    }
}
