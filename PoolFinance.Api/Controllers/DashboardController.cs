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
        // 1. Выручка
        var completedTx = await _context.Transactions
            .Where(t => t.Status == "Completed")
            .ToListAsync();

        var totalRevenue = completedTx.Sum(t => t.Amount);

        var weekAgo = DateTime.UtcNow.AddDays(-7);
        var weeklyRevenue = completedTx
            .Where(t => t.CreatedAt >= weekAgo)
            .Sum(t => t.Amount);

        var incomeByCategoryRaw = completedTx
            .GroupBy(t => t.ServiceItem)
            .Select(g => new
            {
                Name = g.Key,
                Total = g.Sum(t => t.Amount)
            })
            .OrderByDescending(x => x.Total)
            .ToList();

        var totalForCategories = incomeByCategoryRaw.Sum(x => x.Total);
        var incomeStructure = incomeByCategoryRaw.Select(x => new
        {
            Name = x.Name,
            Value = totalForCategories > 0 ? (int)Math.Round((x.Total / totalForCategories) * 100) : 0,
            Amount = x.Total
        }).ToList();

        // 2. Расходы бассейна ПолесГУ
        var paidExpenses = await _context.Expenses
            .Where(e => e.Status == "Paid")
            .ToListAsync();

        var totalExpenses = paidExpenses.Sum(e => e.Amount);
        var weeklyExpenses = paidExpenses
            .Where(e => e.ExpenseDate >= weekAgo)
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

        // 3. Клиенты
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

        // 4. Динамика по дням за последние 7 дней (Выручка + Расходы + Чистый баланс +/-)
        var ruCulture = new CultureInfo("ru-RU");
        var last7Days = Enumerable.Range(0, 7)
            .Select(i => DateTime.UtcNow.Date.AddDays(-6 + i))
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

        var financialDynamics = last7Days.Select(date =>
        {
            var dayRev = completedTx
                .Where(t => t.CreatedAt.Date == date)
                .Sum(t => t.Amount);

            var dayExp = paidExpenses
                .Where(e => e.ExpenseDate.Date == date)
                .Sum(e => e.Amount);

            return new
            {
                Day = date.ToString("dd.MM"),
                DayLabel = ruCulture.DateTimeFormat.GetAbbreviatedDayName(date.DayOfWeek),
                Revenue = dayRev,
                Expenses = dayExp,
                Balance = dayRev - dayExp
            };
        }).ToList();

        var netBalance = totalRevenue - totalExpenses;
        var weeklyNetBalance = weeklyRevenue - weeklyExpenses;

        return Ok(new
        {
            TotalRevenue = totalRevenue,
            WeeklyRevenue = weeklyRevenue,
            TotalExpenses = totalExpenses,
            WeeklyExpenses = weeklyExpenses,
            NetBalance = netBalance,
            WeeklyNetBalance = weeklyNetBalance,
            IncomeStructure = incomeStructure,
            ExpenseStructure = expenseStructure,
            TotalMembers = totalMembers,
            MemberCategories = memberCategories,
            DailyRevenue = dailyRevenue,
            FinancialDynamics = financialDynamics
        });
    }
}