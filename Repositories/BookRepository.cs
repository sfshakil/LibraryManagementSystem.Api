using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;
    public BookRepository(LibraryDbContext db) { _db = db; }

    public async Task AddAsync(Book book) { _db.Books.Add(book); await _db.SaveChangesAsync(); }
    public async Task DeleteAsync(int id) { var b = await _db.Books.FindAsync(id); if (b!=null){ _db.Books.Remove(b); await _db.SaveChangesAsync(); }}
    public async Task<IEnumerable<Book>> GetAllAsync() => await _db.Books.Include(b => b.Author).Include(b => b.Category).ToListAsync();
    public async Task<Book?> GetByIdAsync(int id) => await _db.Books.Include(b => b.Author).Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);
    public async Task UpdateAsync(Book book) { _db.Books.Update(book); await _db.SaveChangesAsync(); }
}
