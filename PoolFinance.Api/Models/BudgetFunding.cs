namespace PoolFinance.Api.Models;

public class BudgetFunding
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Source { get; set; } = "Бюджет ПолесГУ";
    public decimal Amount { get; set; }
    public string? Purpose { get; set; }
    public DateTime FundingDate { get; set; } = DateTime.UtcNow;
}