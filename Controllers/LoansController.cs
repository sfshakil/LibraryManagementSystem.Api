using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _service;
    public LoansController(ILoanService service) { _service = service; }

    [HttpPost("borrow")]
    public async Task<IActionResult> Borrow([FromBody] BorrowRequest req)
    {
        var loan = await _service.BorrowAsync(req.BookId, req.MemberId, req.Days);
        return Ok(loan);
    }

    [HttpPost("return")]
    public async Task<IActionResult> Return([FromBody] ReturnRequest req)
    {
        await _service.ReturnAsync(req.LoanId);
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var loan = await _service.GetByIdAsync(id);
        if (loan == null) return NotFound();
        return Ok(loan);
    }
}

public record BorrowRequest(int BookId, int MemberId, int Days);
public record ReturnRequest(int LoanId);
