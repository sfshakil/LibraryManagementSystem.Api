using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? ISBN { get; set; }

    public DateTime? PublishedDate { get; set; }

    public int CopiesTotal { get; set; } = 1;
    public int CopiesAvailable { get; set; } = 1;

    public int? AuthorId { get; set; }
    public Author? Author { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
