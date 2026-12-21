namespace PoolFinance.Api.Models;

public class Service
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Duration { get; set; } = "45 мин";
    public string? Description { get; set; }
    public int VisitsLimit { get; set; } = 1; // 1 для разового, 4 или 8 для абонемента

    // Предметная область ПолесГУ
    public string Category { get; set; } = "Разовое посещение"; // Разовое посещение | Абонемент | Совместный сеанс | Обучение плаванию
    public string PoolZone { get; set; } = "Большой бассейн (25×50 м)"; // Большой бассейн (25×50 м) | Малый бассейн
    public bool IsAvailable { get; set; } = true; // false — закрыто на плановый ремонт
}