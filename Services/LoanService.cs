using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

public class LoanService : ILoanService
{
    private readonly ILoanRepository _loanRepo;
    private readonly IBookRepository _bookRepo;
    private readonly IMemberRepository _memberRepo;

    public LoanService(ILoanRepository loanRepo, IBookRepository bookRepo, IMemberRepository memberRepo)
    {
        _loanRepo = loanRepo;
        _bookRepo = bookRepo;
        _memberRepo = memberRepo;
    }

    public async Task<Loan> BorrowAsync(int bookId, int memberId, int days)
    {
        var book = await _bookRepo.GetByIdAsync(bookId) ?? throw new KeyNotFoundException("Book not found");
        var member = await _memberRepo.GetByIdAsync(memberId) ?? throw new KeyNotFoundException("Member not found");
        if (!member.IsActive) throw new InvalidOperationException("Member is not active");
        if (book.CopiesAvailable <= 0) throw new InvalidOperationException("No copies available");

        book.CopiesAvailable--;
        await _bookRepo.UpdateAsync(book);

        var loan = new Loan { BookId = bookId, MemberId = memberId, BorrowedAt = DateTime.UtcNow, DueAt = DateTime.UtcNow.AddDays(days), Status = LoanStatus.Borrowed };
        await _loanRepo.AddAsync(loan);
        return loan;
    }

    public async Task ReturnAsync(int loanId)
    {
        var loan = await _loanRepo.GetByIdAsync(loanId) ?? throw new KeyNotFoundException("Loan not found");
        if (loan.ReturnedAt != null) throw new InvalidOperationException("Already returned");
        loan.ReturnedAt = DateTime.UtcNow;
        loan.Status = loan.DueAt < loan.ReturnedAt ? LoanStatus.Overdue : LoanStatus.Returned;
        await _loanRepo.UpdateAsync(loan);

        var book = await _bookRepo.GetByIdAsync(loan.BookId);
        if (book != null)
        {
            book.CopiesAvailable++;
            await _bookRepo.UpdateAsync(book);
        }
    }

    public Task<Loan?> GetByIdAsync(int id) => _loanRepo.GetByIdAsync(id);
    public Task<IEnumerable<Loan>> GetAllAsync() => _loanRepo.GetAllAsync();
}
