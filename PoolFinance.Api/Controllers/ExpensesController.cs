using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoolFinance.Api.Data;
using PoolFinance.Api.Models;

namespace PoolFinance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ExpensesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/expenses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Expense>>> GetExpenses()
    {
        var expenses = await _context.Expenses
            .OrderByDescending(e => e.ExpenseDate)
            .ThenByDescending(e => e.Id)
            .ToListAsync();

        return Ok(expenses);
    }

    // POST: api/expenses
    [HttpPost]
    public async Task<ActionResult<Expense>> CreateExpense([FromBody] CreateExpenseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Amount <= 0)
            return BadRequest(new { message = "Укажите название расхода и сумму больше 0" });

        var expense = new Expense
        {
            Title = dto.Title.Trim(),
            Category = string.IsNullOrWhiteSpace(dto.Category) ? "Коммунальные услуги" : dto.Category,
            Amount = dto.Amount,
            PoolZone = string.IsNullOrWhiteSpace(dto.PoolZone) ? "Весь комплекс УСК «Волна»" : dto.PoolZone,
            Vendor = string.IsNullOrWhiteSpace(dto.Vendor) ? null : dto.Vendor.Trim(),
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            Status = "Paid",
            ExpenseDate = dto.ExpenseDate?.ToUniversalTime() ?? DateTime.UtcNow
        };

        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();

        return Ok(expense);
    }

    // DELETE: api/expenses/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var expense = await _context.Expenses.FindAsync(id);
        if (expense == null)
            return NotFound(new { message = "Расход не найден" });

        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class CreateExpenseDto
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Коммунальные услуги";
    public decimal Amount { get; set; }
    public string PoolZone { get; set; } = "Весь комплекс УСК «Волна»";
    public string? Vendor { get; set; }
    public string? Description { get; set; }
    public DateTime? ExpenseDate { get; set; }
}