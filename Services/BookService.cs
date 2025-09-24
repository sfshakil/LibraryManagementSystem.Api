using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;
    public BookService(IBookRepository repo) { _repo = repo; }

    public async Task<Book> CreateAsync(Book book)
    {
        if (book.CopiesAvailable > book.CopiesTotal) book.CopiesAvailable = book.CopiesTotal;
        await _repo.AddAsync(book);
        return book;
    }

    public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    public Task<IEnumerable<Book>> GetAllAsync() => _repo.GetAllAsync();
    public Task<Book?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    public async Task UpdateAsync(int id, Book book)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null) throw new KeyNotFoundException("Book not found");
        existing.Title = book.Title;
        existing.ISBN = book.ISBN;
        existing.PublishedDate = book.PublishedDate;
        existing.CopiesTotal = book.CopiesTotal;
        existing.CopiesAvailable = book.CopiesAvailable;
        existing.AuthorId = book.AuthorId;
        existing.CategoryId = book.CategoryId;
        await _repo.UpdateAsync(existing);
    }
}
