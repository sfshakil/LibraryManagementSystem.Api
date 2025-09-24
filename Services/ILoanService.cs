using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

public interface ILoanService
{
    Task<Loan?> GetByIdAsync(int id);
    Task<IEnumerable<Loan>> GetAllAsync();
    Task<Loan> BorrowAsync(int bookId, int memberId, int days);
    Task ReturnAsync(int loanId);
}
