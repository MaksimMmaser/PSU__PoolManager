namespace PoolFinance.Api.Models;

public class Expense
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    // Категория: Коммунальные услуги | Зарплаты и ФСЗН | Капремонт и ТО | Химия и водоподготовка | Прочее
    public string Category { get; set; } = "Коммунальные услуги";

    public decimal Amount { get; set; }

    // Объект: Большой бассейн (50 м) | Малый бассейн (25 м) | Весь комплекс УСК «Волна»
    public string PoolZone { get; set; } = "Весь комплекс УСК «Волна»";

    public string? Vendor { get; set; }
    public string? Description { get; set; }

    // Paid | Planned
    public string Status { get; set; } = "Paid";

    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
}