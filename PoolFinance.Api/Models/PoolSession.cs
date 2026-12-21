namespace PoolFinance.Api.Models;

public class PoolSession
{
    public int Id { get; set; }

    // Тип чаши: BigPool (50м / 10 дорожек) | SmallPool (25м / 4 дорожки)
    public string PoolType { get; set; } = "BigPool";

    // Номер дорожки: 1..10 для большого, 1..4 для малого
    public int LaneNumber { get; set; }

    // День недели: Monday, Tuesday, etc.
    public string DayOfWeek { get; set; } = "Monday";

    // Временной слот (45 мин): "09:15 - 10:00", "13:00 - 13:45" и т.д.
    public string TimeSlot { get; set; } = string.Empty;

    // Тип активности: FreeSwim, KidsSwimming, AdultsSwimming, StudentSection, ParentChild, PrivateHire
    public string Activity { get; set; } = "FreeSwim";

    // Текущее число записанных людей
    public int Occupancy { get; set; } = 0;

    // Максимальная вместимость дорожки
    public int MaxCapacity { get; set; } = 8;

    // Тренер или организация-арендатор (отдельно от списка записанных клиентов)
    public string? Instructor { get; set; }

    // Список записанных посетителей (через запятую)
    public string? Trainer { get; set; }
}