using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public enum LoanStatus { Borrowed, Returned, Overdue }

public class Loan
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BookId { get; set; }
    public Book? Book { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public LoanStatus Status { get; set; } = LoanStatus.Borrowed;
}
