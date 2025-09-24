using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

public interface IMemberService
{
    Task<Member?> GetByIdAsync(int id);
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member> CreateAsync(Member member);
    Task UpdateAsync(int id, Member member);
    Task DeleteAsync(int id);
}
