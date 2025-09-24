using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _db;
    public LoanRepository(LibraryDbContext db) { _db = db; }

    public async Task AddAsync(Loan loan) { _db.Loans.Add(loan); await _db.SaveChangesAsync(); }
    public async Task UpdateAsync(Loan loan) { _db.Loans.Update(loan); await _db.SaveChangesAsync(); }
    public async Task<Loan?> GetByIdAsync(int id) => await _db.Loans.Include(l=>l.Book).Include(l=>l.Member).FirstOrDefaultAsync(l=>l.Id==id);
    public async Task<IEnumerable<Loan>> GetAllAsync() => await _db.Loans.Include(l=>l.Book).Include(l=>l.Member).ToListAsync();
}
