using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _db;
    public MemberRepository(LibraryDbContext db) { _db = db; }

    public async Task AddAsync(Member member) { _db.Members.Add(member); await _db.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var m = await _db.Members.FindAsync(id); if (m!=null){ _db.Members.Remove(m); await _db.SaveChangesAsync(); }}
    public async Task<IEnumerable<Member>> GetAllAsync() => await _db.Members.ToListAsync();
    public async Task<Member?> GetByIdAsync(int id) => await _db.Members.FindAsync(id);
    public async Task UpdateAsync(Member member) { _db.Members.Update(member); await _db.SaveChangesAsync(); }
}
