using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoolFinance.Api.Data;

namespace PoolFinance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<object>> GetDashboardSummary()
    {
        var today = DateTime.UtcNow.Date;
        var monthAgo = today.AddDays(-30);
        var weekAgo = today.AddDays(-7);

        var completedTx = await _context.Transactions
            .Where(t => t.Status == "Completed" && t.CreatedAt.Date >= monthAgo)
            .ToListAsync();

        var totalRevenue = completedTx.Sum(t => t.Amount);
        var weeklyRevenue = completedTx
            .Where(t => t.CreatedAt.Date >= weekAgo)
            .Sum(t => t.Amount);

        var incomeByCategoryRaw = completedTx
            .GroupBy(t => t.ServiceItem)
            .Select(g => new
            {
                Name = g.Key,
                Total = g.Sum(t => t.Amount),
                Quantity = g.Sum(t => t.Quantity)
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        var totalForCategories = incomeByCategoryRaw.Sum(x => x.Total);
        var incomeStructure = incomeByCategoryRaw.Select(x => new
        {
            Name = x.Name,
            Value = totalForCategories > 0 ? (int)Math.Round((x.Total / totalForCategories) * 100) : 0,
            Amount = x.Total,
            Quantity = x.Quantity
        }).ToList();

        var paidExpenses = await _context.Expenses
            .Where(e => e.Status == "Paid" && e.ExpenseDate.Date >= monthAgo)
            .ToListAsync();

        var totalExpenses = paidExpenses.Sum(e => e.Amount);
        var weeklyExpenses = paidExpenses
            .Where(e => e.ExpenseDate.Date >= weekAgo)
            .Sum(e => e.Amount);

        var expenseByCategoryRaw = paidExpenses
            .GroupBy(e => e.Category)
            .Select(g => new
            {
                Name = g.Key,
                Total = g.Sum(e => e.Amount)
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        var expenseStructure = expenseByCategoryRaw.Select(x => new
        {
            Name = x.Name,
            Value = totalExpenses > 0 ? (int)Math.Round((x.Total / totalExpenses) * 100) : 0,
            Amount = x.Total
        }).ToList();

        var budgetFundings = await _context.BudgetFundings
            .Where(b => b.FundingDate.Date >= monthAgo)
            .OrderByDescending(b => b.FundingDate)
            .ToListAsync();

        var totalBudgetFunding = budgetFundings.Sum(b => b.Amount);
        var weeklyBudgetFunding = budgetFundings
            .Where(b => b.FundingDate.Date >= weekAgo)
            .Sum(b => b.Amount);

        var totalMembers = await _context.Clients.CountAsync();
        var memberCategoriesRaw = await _context.Clients
            .GroupBy(c => c.Category)
            .Select(g => new
            {
                Name = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        var memberCategories = memberCategoriesRaw.Select(x => new
        {
            Name = x.Name,
            Value = totalMembers > 0 ? (int)Math.Round(((double)x.Count / totalMembers) * 100) : 0,
            Count = x.Count
        }).ToList();

        var ruCulture = new CultureInfo("ru-RU");
        var last7Days = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-6 + i))
            .ToList();

        var dailyRevenue = last7Days.Select(date =>
        {
            var dayRev = completedTx
                .Where(t => t.CreatedAt.Date == date)
                .Sum(t => t.Amount);

            return new
            {
                Day = ruCulture.DateTimeFormat.GetAbbreviatedDayName(date.DayOfWeek),
                Amount = dayRev
            };
        }).ToList();

        var weekBuckets = new[]
        {
            new { Start = today.AddDays(-29), End = today.AddDays(-22), Label = "Нед 1" },
            new { Start = today.AddDays(-21), End = today.AddDays(-15), Label = "Нед 2" },
            new { Start = today.AddDays(-14), End = today.AddDays(-8),  Label = "Нед 3" },
            new { Start = today.AddDays(-7),  End = today,              Label = "Нед 4" }
        };

        var financialDynamics = weekBuckets.Select(w =>
        {
            var rev = completedTx
                .Where(t => t.CreatedAt.Date >= w.Start && t.CreatedAt.Date <= w.End)
                .Sum(t => t.Amount);

            var exp = paidExpenses
                .Where(e => e.ExpenseDate.Date >= w.Start && e.ExpenseDate.Date <= w.End)
                .Sum(e => e.Amount);

            var fund = budgetFundings
                .Where(b => b.FundingDate.Date >= w.Start && b.FundingDate.Date <= w.End)
                .Sum(b => b.Amount);

            return new
            {
                Day = $"{w.Label} ({w.Start:dd.MM}–{w.End:dd.MM})",
                Revenue = rev,
                Funding = fund,
                Expenses = exp,
                OperatingBalance = rev - exp,
                FinalBalance = rev + fund - exp
            };
        }).ToList();

        var operatingBalance = totalRevenue - totalExpenses;
        var finalBalance = totalRevenue + totalBudgetFunding - totalExpenses;

        return Ok(new
        {
            TotalRevenue = totalRevenue,
            WeeklyRevenue = weeklyRevenue,
            TotalExpenses = totalExpenses,
            WeeklyExpenses = weeklyExpenses,
            TotalBudgetFunding = totalBudgetFunding,
            WeeklyBudgetFunding = weeklyBudgetFunding,
            OperatingBalance = operatingBalance,
            FinalBalance = finalBalance,
            NetBalance = finalBalance,
            IncomeStructure = incomeStructure,
            ExpenseStructure = expenseStructure,
            BudgetFundings = budgetFundings,
            TotalMembers = totalMembers,
            MemberCategories = memberCategories,
            DailyRevenue = dailyRevenue,
            FinancialDynamics = financialDynamics
        });
    }
}