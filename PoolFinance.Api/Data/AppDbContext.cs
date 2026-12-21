using Microsoft.EntityFrameworkCore;
using PoolFinance.Api.Models;

namespace PoolFinance.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<PoolSession> PoolSessions => Set<PoolSession>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<BudgetFunding> BudgetFundings => Set<BudgetFunding>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var seedDate = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

        // 1. Услуги плавательного комплекса ПолесГУ (г. Пинск, приказ ректора № 366)
        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Title = "Большой бассейн (25×50 м) — Разовое", Price = 8.50m, Duration = "45 мин", VisitsLimit = 1, Category = "Разовое посещение", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Разовое посещение плавательного бассейна 25×50 м, время плавания 45 мин." },
            new Service { Id = 2, Title = "Большой бассейн — Абонемент (4 посещения)", Price = 34.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 4, Category = "Абонемент", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Абонемент на 4 посещения большого бассейна. Срок действия — 6 месяцев со дня приобретения." },
            new Service { Id = 3, Title = "Большой бассейн — Абонемент (8 посещений)", Price = 68.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 8, Category = "Абонемент", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Абонемент на 8 посещений большого бассейна. Срок действия — 6 месяцев со дня приобретения." },
            new Service { Id = 4, Title = "Малый бассейн — Разовое посещение", Price = 6.00m, Duration = "45 мин", VisitsLimit = 1, Category = "Разовое посещение", PoolZone = "Малый бассейн", IsAvailable = false, Description = "Разовое посещение малого спортивного бассейна (45 мин). Временно закрыт на плановый ремонт." },
            new Service { Id = 5, Title = "Малый бассейн — Абонемент (4 посещения)", Price = 24.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 4, Category = "Абонемент", PoolZone = "Малый бассейн", IsAvailable = false, Description = "Абонемент на 4 посещения малого бассейна (срок 6 мес.). Временно закрыт на плановый ремонт." },
            new Service { Id = 6, Title = "Малый бассейн — Абонемент (8 посещений)", Price = 48.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 8, Category = "Абонемент", PoolZone = "Малый бассейн", IsAvailable = false, Description = "Абонемент на 8 посещений малого бассейна (срок 6 мес.). Временно закрыт на плановый ремонт." },
            new Service { Id = 7, Title = "Совместное посещение (ребёнок + взрослый)", Price = 11.40m, Duration = "45 мин", VisitsLimit = 1, Category = "Совместный сеанс", PoolZone = "Малый бассейн", IsAvailable = false, Description = "Разовое совместное посещение малого бассейна (ребёнок с 3 лет + 1 взрослый, 45 мин). Плановый ремонт." },
            new Service { Id = 8, Title = "Обучение плаванию (дети) — Разовое", Price = 11.00m, Duration = "45 мин", VisitsLimit = 1, Category = "Обучение плаванию", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Групповое занятие с тренером ПолесГУ (Мельникова О.В., Скорина А.А., Беленко В.Н.)." },
            new Service { Id = 9, Title = "Обучение плаванию (дети) — 4 посещения", Price = 44.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 4, Category = "Обучение плаванию", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Абонемент в детскую группу обучения плаванию (тренер Мельникова О.В.). Срок действия — 6 месяцев." },
            new Service { Id = 10, Title = "Обучение плаванию (дети) — 8 посещений", Price = 88.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 8, Category = "Обучение плаванию", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Абонемент в детскую группу обучения плаванию (тренер Мельникова О.В.). Срок действия — 6 месяцев." },
            new Service { Id = 11, Title = "Обучение плаванию (взрослые) — Разовое", Price = 16.00m, Duration = "45 мин", VisitsLimit = 1, Category = "Обучение плаванию", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Обучение плаванию в группе для взрослых (тренер Мельникова О.В.)." },
            new Service { Id = 12, Title = "Обучение плаванию (взрослые) — 4 посещения", Price = 64.00m, Duration = "6 мес. (сеанс 45 мин)", VisitsLimit = 4, Category = "Обучение плаванию", PoolZone = "Большой бассейн (25×50 м)", IsAvailable = true, Description = "Абонемент на обучение плаванию в группе для взрослых (тренер Мельникова О.В.). Срок действия — 6 месяцев." }
        );

        // 2. База клиентов (280 человек — реалистично для Пинска)
        var clients = new List<Client>
        {
            new() { Id = 1, FullName = "Максим Савчук", Category = "Students PGU", Phone = "+375 29 612-34-11", VisitsLeft = 7, CreatedAt = seedDate },
            new() { Id = 2, FullName = "Дарья Лебедева", Category = "Students PGU", Phone = "+375 33 345-78-22", VisitsLeft = 6, CreatedAt = seedDate },
            new() { Id = 3, FullName = "Илья Кравчук", Category = "Students PGU", Phone = "+375 29 721-90-45", VisitsLeft = 5, CreatedAt = seedDate },
            new() { Id = 4, FullName = "Анастасия Ковалёва", Category = "Students PGU", Phone = "+375 44 512-18-90", VisitsLeft = 4, CreatedAt = seedDate },
            new() { Id = 5, FullName = "Владислав Мороз", Category = "Students PGU", Phone = "+375 29 884-12-03", VisitsLeft = 8, CreatedAt = seedDate },
            new() { Id = 6, FullName = "Екатерина Новик", Category = "Students PGU", Phone = "+375 33 601-44-19", VisitsLeft = 3, CreatedAt = seedDate },
            new() { Id = 7, FullName = "Никита Волков", Category = "Students PGU", Phone = "+375 29 550-29-87", VisitsLeft = 6, CreatedAt = seedDate },
            new() { Id = 8, FullName = "Полина Соколова", Category = "Students PGU", Phone = "+375 44 772-65-30", VisitsLeft = 7, CreatedAt = seedDate },
            new() { Id = 9, FullName = "Артём Громов", Category = "Staff PGU", Phone = "+375 29 633-14-52", VisitsLeft = 5, CreatedAt = seedDate },
            new() { Id = 10, FullName = "Ольга Карпович", Category = "Staff PGU", Phone = "+375 29 790-81-16", VisitsLeft = 4, CreatedAt = seedDate },
            new() { Id = 11, FullName = "Сергей Мельник", Category = "Staff PGU", Phone = "+375 44 318-27-64", VisitsLeft = 6, CreatedAt = seedDate },
            new() { Id = 12, FullName = "Елена Жук", Category = "Staff PGU", Phone = "+375 33 412-55-08", VisitsLeft = 3, CreatedAt = seedDate },
            new() { Id = 13, FullName = "Дмитрий Богданович", Category = "External", Phone = "+375 29 645-93-21", VisitsLeft = 2, CreatedAt = seedDate },
            new() { Id = 14, FullName = "Татьяна Литвинчук", Category = "External", Phone = "+375 44 820-11-47", VisitsLeft = 5, CreatedAt = seedDate },
            new() { Id = 15, FullName = "Матвей Ярошевич", Category = "External", Phone = "+375 29 508-76-33", VisitsLeft = 7, CreatedAt = seedDate },
            new() { Id = 16, FullName = "София Гриневич", Category = "External", Phone = "+375 33 915-02-84", VisitsLeft = 6, CreatedAt = seedDate },
            new() { Id = 17, FullName = "Кирилл Демьянюк", Category = "External", Phone = "+375 29 734-61-09", VisitsLeft = 4, CreatedAt = seedDate },
            new() { Id = 18, FullName = "Вероника Пашкевич", Category = "External", Phone = "+375 44 629-48-15", VisitsLeft = 3, CreatedAt = seedDate }
        };

        string[] maleFirst = ["Алексей", "Андрей", "Антон", "Богдан", "Вадим", "Виктор", "Глеб", "Даниил", "Денис", "Егор", "Иван", "Константин", "Михаил", "Николай", "Олег", "Павел", "Роман", "Станислав", "Тимур", "Юрий"];
        string[] maleLast = ["Абрамович", "Баранов", "Василевский", "Голубев", "Данилюк", "Ермаков", "Жданов", "Зайцев", "Иванов", "Казаков", "Климович", "Козлов", "Кузьмич", "Лазарев", "Макаров", "Нестерович", "Орлов", "Петрович", "Поляков", "Романов", "Сидоров", "Тарасевич", "Ульянов", "Филиппов", "Шевчук"];
        string[] femaleFirst = ["Алина", "Анна", "Валерия", "Вера", "Виктория", "Галина", "Диана", "Евгения", "Ирина", "Кристина", "Ксения", "Лариса", "Марина", "Мария", "Надежда", "Наталья", "Оксана", "Светлана", "Ульяна", "Юлия"];
        string[] femaleLast = ["Адамович", "Белова", "Воронова", "Гончарова", "Демидова", "Егорова", "Зуева", "Калинина", "Ковалёва", "Козлова", "Кузнецова", "Лапицкая", "Маркова", "Михайлова", "Николаева", "Орлова", "Павлова", "Петрова", "Романова", "Сафонова", "Смирнова", "Соловьёва", "Тихонова", "Фёдорова", "Шевченко"];
        string[] ops = ["29", "33", "44"];

        for (int i = 19; i <= 280; i++)
        {
            bool isMale = i % 2 == 1;
            int idx = i - 19;
            string fullName = isMale
                ? $"{maleFirst[idx % maleFirst.Length]} {maleLast[(idx / maleFirst.Length + idx) % maleLast.Length]}"
                : $"{femaleFirst[idx % femaleFirst.Length]} {femaleLast[(idx / femaleFirst.Length + idx) % femaleLast.Length]}";

            int catMod = i % 20;
            string cat = catMod < 11 ? "Students PGU" : (catMod < 14 ? "Staff PGU" : "External");

            string op = ops[i % ops.Length];
            int p1 = 100 + ((i * 37) % 899);
            int p2 = 10 + ((i * 13) % 89);
            int p3 = 10 + ((i * 29) % 89);

            clients.Add(new Client
            {
                Id = i,
                FullName = fullName,
                Category = cat,
                Phone = $"+375 {op} {p1:D3}-{p2:D2}-{p3:D2}",
                VisitsLeft = i % 9,
                CreatedAt = seedDate.AddDays(-(i % 30))
            });
        }

        modelBuilder.Entity<Client>().HasData(clients.ToArray());

        // 3. Транзакции за месяц (22.11–21.12): строго Количество × Тариф = 5 574.50 BYN
        modelBuilder.Entity<Transaction>().HasData(
            new Transaction { Id = 20141, ClientId = null, ClientName = "СДЮШОР г. Пинск (договор аренды)", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 6, Amount = 408.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 11, 23, 11, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20142, ClientId = null, ClientName = "Касса УСК «Волна» (разовые за 22–29.11)", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Quantity = 48, Amount = 408.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 11, 25, 19, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20143, ClientId = null, ClientName = "Детская группа (абонементы, 1-я нед.)", ServiceId = 9, ServiceItem = "Обучение плаванию (дети) — 4 посещения", Quantity = 8, Amount = 352.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 11, 27, 15, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20144, ClientId = null, ClientName = "Касса УСК «Волна» (абонементы 4 пос.)", ServiceId = 2, ServiceItem = "Большой бассейн — Абонемент (4 посещения)", Quantity = 4, Amount = 136.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 11, 28, 18, 0, 0, DateTimeKind.Utc) },

            new Transaction { Id = 20145, ClientId = null, ClientName = "ОАО «Пинскдрев» (сотрудники)", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 8, Amount = 544.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20146, ClientId = null, ClientName = "Касса УСК «Волна» (разовые за 30.11–06.12)", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Quantity = 52, Amount = 442.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 2, 19, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20147, ClientId = null, ClientName = "Взрослая группа обучения (декабрь)", ServiceId = 12, ServiceItem = "Обучение плаванию (взрослые) — 4 посещения", Quantity = 4, Amount = 256.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 4, 18, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20148, ClientId = null, ClientName = "Детская группа (разовые занятия)", ServiceId = 8, ServiceItem = "Обучение плаванию (дети) — Разовое", Quantity = 10, Amount = 110.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 5, 16, 0, 0, DateTimeKind.Utc) },

            new Transaction { Id = 20149, ClientId = null, ClientName = "Пинский медколледж (оздоровление)", ServiceId = 2, ServiceItem = "Большой бассейн — Абонемент (4 посещения)", Quantity = 10, Amount = 340.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 7, 15, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20150, ClientId = null, ClientName = "Касса УСК «Волна» (разовые за 07–13.12)", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Quantity = 54, Amount = 459.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 9, 19, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20151, ClientId = null, ClientName = "Детская группа — абонементы (8 пос.)", ServiceId = 10, ServiceItem = "Обучение плаванию (дети) — 8 посещений", Quantity = 4, Amount = 352.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 11, 14, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20152, ClientId = null, ClientName = "Касса УСК «Волна» (абонементы 8 пос.)", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 3, Amount = 204.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 13, 18, 0, 0, DateTimeKind.Utc) },

            new Transaction { Id = 20153, ClientId = 1, ClientName = "Максим Савчук", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 1, Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 16, 10, 15, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20154, ClientId = 15, ClientName = "Матвей Ярошевич", ServiceId = 10, ServiceItem = "Обучение плаванию (дети) — 8 посещений", Quantity = 1, Amount = 88.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 17, 14, 20, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20155, ClientId = null, ClientName = "ОАО «Кузлитмаш» (оздоровление)", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 6, Amount = 408.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 17, 16, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20156, ClientId = 9, ClientName = "Артём Громов", ServiceId = 2, ServiceItem = "Большой бассейн — Абонемент (4 посещения)", Quantity = 1, Amount = 34.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 18, 9, 40, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20157, ClientId = 13, ClientName = "Дмитрий Богданович", ServiceId = 12, ServiceItem = "Обучение плаванию (взрослые) — 4 посещения", Quantity = 1, Amount = 64.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 18, 17, 10, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20158, ClientId = 2, ClientName = "Дарья Лебедева", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 1, Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 19, 11, 5, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20159, ClientId = 16, ClientName = "София Гриневич", ServiceId = 9, ServiceItem = "Обучение плаванию (дети) — 4 посещения", Quantity = 1, Amount = 44.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 19, 15, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20160, ClientId = 14, ClientName = "Татьяна Литвинчук", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Quantity = 1, Amount = 8.50m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 20, 12, 45, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20161, ClientId = 11, ClientName = "Сергей Мельник", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 1, Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 20, 16, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20162, ClientId = null, ClientName = "Касса УСК «Волна» (разовые за 14–21.12)", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Quantity = 58, Amount = 493.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 20, 19, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20163, ClientId = 5, ClientName = "Владислав Мороз", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Quantity = 1, Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 21, 9, 10, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20164, ClientId = 18, ClientName = "Вероника Пашкевич", ServiceId = 11, ServiceItem = "Обучение плаванию (взрослые) — Разовое", Quantity = 1, Amount = 16.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 21, 13, 25, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20165, ClientId = null, ClientName = "Касса УСК «Волна» (абонементы 4 пос.)", ServiceId = 2, ServiceItem = "Большой бассейн — Абонемент (4 посещения)", Quantity = 4, Amount = 136.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 21, 17, 15, 0, DateTimeKind.Utc) }
        );

        // 4. Расходы за месяц (19 930.59 BYN): 2 выплаты ФОТ + коммуналка + капремонт + химия
        modelBuilder.Entity<Expense>().HasData(
            new Expense { Id = 1, Title = "Водоснабжение и водоотведение за месяц (250 м³ × 3.10 BYN)", Category = "Коммунальные услуги", Amount = 775.00m, PoolZone = "Весь комплекс УСК «Волна»", Vendor = "КПУП «Пинскводоканал»", Description = "Подпитка испарения, промывка фильтров и душевые раздевалок.", Status = "Paid", ExpenseDate = new DateTime(2026, 11, 24, 10, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 2, Title = "Реагенты: жидкий гипохлорит натрия («Дельхлор»), коагулянт, pH-", Category = "Химия и водоподготовка", Amount = 540.00m, PoolZone = "Большой бассейн (50 м)", Vendor = "ЗАО «БелАсептика» / ООО «Акваполис»", Description = "Поддержание нормативного уровня хлора (0.3–0.5 мг/л) и pH (7.2–7.6).", Status = "Paid", ExpenseDate = new DateTime(2026, 11, 26, 14, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 3, Title = "Электроэнергия за месяц: насосы 24/7, вентиляция (4200 кВт·ч × 0.34 BYN)", Category = "Коммунальные услуги", Amount = 1428.00m, PoolZone = "Большой бассейн (50 м)", Vendor = "РУП «Брестэнерго» (Пинские электросети)", Description = "Циркуляционные насосы фильтрации, осушители воздуха и освещение зала.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 3, 11, 30, 0, DateTimeKind.Utc) },
            new Expense { Id = 4, Title = "ФОТ штата бассейна — 1-я выплата за месяц (аванс, 12 ставок)", Category = "Зарплаты и ФСЗН", Amount = 4800.00m, PoolZone = "Весь комплекс УСК «Волна»", Vendor = "Тренеры, кассиры, техник ВКХ, КИПиА, спасатели", Description = "Первая из 2 выплат в месяц по штатному расписанию бассейна г. Пинск.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 5, Title = "Плановый капремонт малого бассейна (гидроизоляция и плитка)", Category = "Капремонт и ТО", Amount = 1450.00m, PoolZone = "Малый бассейн (25 м)", Vendor = "ОАО «Стройтрест №2» (г. Пинск)", Description = "Этап капитального ремонта чаши малого спортивного бассейна 25 м.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 10, 13, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 6, Title = "Лабораторный санитарно-эпидемиологический контроль воды", Category = "Химия и водоподготовка", Amount = 290.00m, PoolZone = "Весь комплекс УСК «Волна»", Vendor = "ГУ «Пинский зональный ЦГиЭ»", Description = "Микробиологический и химический анализ проб воды чаши и смывов.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 11, 9, 30, 0, DateTimeKind.Utc) },
            new Expense { Id = 7, Title = "Хозинвентарь, дезсредства для раздевалок и аптечка медпункта", Category = "Прочее", Amount = 210.00m, PoolZone = "Весь комплекс УСК «Волна»", Vendor = "РУП «Брестская фармация» / Хозтовары", Description = "Санитарная обработка обходных дорожек, душевых и медпункта.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 12, 12, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 8, Title = "Теплоснабжение и подогрев воды 27.4°C за месяц (17 Гкал × 229.27 BYN)", Category = "Коммунальные услуги", Amount = 3897.59m, PoolZone = "Большой бассейн (50 м)", Vendor = "РУП «Брестэнерго»", Description = "Подогрев воды и отопление зала по тарифу для бюджетных организаций (229.27 BYN/Гкал).", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 18, 11, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 9, Title = "Текущее ТО автоматики дозирования хлора и теплообменника", Category = "Капремонт и ТО", Amount = 340.00m, PoolZone = "Большой бассейн (50 м)", Vendor = "ЧТУП «Праймпул Сервис»", Description = "Калибровка датчиков КИПиА и чистка пластинчатого теплообменника.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 19, 15, 0, 0, DateTimeKind.Utc) },
            new Expense { Id = 10, Title = "ФОТ штата бассейна — 2-я выплата за месяц (расчёт + ФСЗН 34%)", Category = "Зарплаты и ФСЗН", Amount = 6200.00m, PoolZone = "Весь комплекс УСК «Волна»", Vendor = "Штат 12 чел.: администрация, тренеры, служба водоподготовки", Description = "Вторая из 2 выплат в месяц: окончательный расчёт и отчисления в ФСЗН.", Status = "Paid", ExpenseDate = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc) }
        );

        // 5. Финансирование ПолесГУ и бюджета за месяц (14 900.00 BYN)
        modelBuilder.Entity<BudgetFunding>().HasData(
            new BudgetFunding { Id = 1, Title = "Бюджетная субсидия на содержание УСК «Волна» (ФОТ и коммуналка)", Source = "Республиканский бюджет", Amount = 7600.00m, Purpose = "Компенсация затрат на содержание 50-метрового бассейна как социального объекта г. Пинска", FundingDate = new DateTime(2026, 12, 5, 11, 0, 0, DateTimeKind.Utc) },
            new BudgetFunding { Id = 2, Title = "Целевое финансирование ремонта малого спортивного бассейна", Source = "Целевое финансирование", Amount = 1450.00m, Purpose = "Покрытие сметы на гидроизоляцию и обновление плитки малой чаши 25 м", FundingDate = new DateTime(2026, 12, 10, 14, 0, 0, DateTimeKind.Utc) },
            new BudgetFunding { Id = 3, Title = "Финансирование ПолесГУ: учебные пары физвоспитания и студенческие секции", Source = "Бюджет ПолесГУ", Amount = 5850.00m, Purpose = "Возмещение расходов на обязательные учебные занятия студентов (не проходят через кассу)", FundingDate = new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc) }
        );

        // 6. Расписание бассейнов ПолесГУ
        modelBuilder.Entity<PoolSession>().HasData(
            new PoolSession { Id = 1, PoolType = "BigPool", LaneNumber = 1, DayOfWeek = "Monday", TimeSlot = "09:15 - 10:00", Activity = "StudentSection", Occupancy = 5, MaxCapacity = 10, Instructor = "Мельникова О.В.", Trainer = "Максим Савчук, Дарья Лебедева, Илья Кравчук, Анастасия Ковалёва, Владислав Мороз" },
            new PoolSession { Id = 2, PoolType = "BigPool", LaneNumber = 2, DayOfWeek = "Monday", TimeSlot = "09:15 - 10:00", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Артём Громов, Ольга Карпович, Дмитрий Богданович" },
            new PoolSession { Id = 3, PoolType = "BigPool", LaneNumber = 3, DayOfWeek = "Monday", TimeSlot = "09:15 - 10:00", Activity = "FreeSwim", Occupancy = 2, MaxCapacity = 8, Trainer = "Сергей Мельник, Татьяна Литвинчук" },
            new PoolSession { Id = 4, PoolType = "BigPool", LaneNumber = 4, DayOfWeek = "Monday", TimeSlot = "13:00 - 13:45", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Екатерина Новик, Никита Волков, Елена Жук" },
            new PoolSession { Id = 5, PoolType = "BigPool", LaneNumber = 5, DayOfWeek = "Monday", TimeSlot = "15:30 - 16:15", Activity = "KidsSwimming", Occupancy = 3, MaxCapacity = 10, Instructor = "Скорина А.А.", Trainer = "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" },
            new PoolSession { Id = 6, PoolType = "BigPool", LaneNumber = 6, DayOfWeek = "Monday", TimeSlot = "16:45 - 17:30", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Полина Соколова, Вероника Пашкевич, Дмитрий Богданович" },
            new PoolSession { Id = 7, PoolType = "BigPool", LaneNumber = 7, DayOfWeek = "Monday", TimeSlot = "18:00 - 18:45", Activity = "FreeSwim", Occupancy = 4, MaxCapacity = 8, Trainer = "Максим Савчук, Артём Громов, Татьяна Литвинчук, Сергей Мельник" },
            new PoolSession { Id = 8, PoolType = "BigPool", LaneNumber = 8, DayOfWeek = "Monday", TimeSlot = "18:00 - 18:45", Activity = "PrivateHire", Occupancy = 1, MaxCapacity = 1, Instructor = "Аренда: СДЮШОР г. Пинск" },
            new PoolSession { Id = 9, PoolType = "BigPool", LaneNumber = 9, DayOfWeek = "Monday", TimeSlot = "19:15 - 20:00", Activity = "FreeSwim", Occupancy = 2, MaxCapacity = 8, Trainer = "Дарья Лебедева, Владислав Мороз" },
            new PoolSession { Id = 10, PoolType = "BigPool", LaneNumber = 10, DayOfWeek = "Monday", TimeSlot = "18:00 - 18:45", Activity = "StudentSection", Occupancy = 5, MaxCapacity = 10, Instructor = "Беленко В.Н.", Trainer = "Илья Кравчук, Анастасия Ковалёва, Екатерина Новик, Никита Волков, Полина Соколова" },

            new PoolSession { Id = 11, PoolType = "BigPool", LaneNumber = 1, DayOfWeek = "Tuesday", TimeSlot = "16:45 - 17:30", Activity = "KidsSwimming", Occupancy = 3, MaxCapacity = 10, Instructor = "Мельникова О.В.", Trainer = "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" },
            new PoolSession { Id = 12, PoolType = "BigPool", LaneNumber = 2, DayOfWeek = "Tuesday", TimeSlot = "09:15 - 10:00", Activity = "FreeSwim", Occupancy = 2, MaxCapacity = 8, Trainer = "Ольга Карпович, Елена Жук" },
            new PoolSession { Id = 13, PoolType = "BigPool", LaneNumber = 5, DayOfWeek = "Tuesday", TimeSlot = "13:00 - 13:45", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Максим Савчук, Сергей Мельник, Вероника Пашкевич" },
            new PoolSession { Id = 14, PoolType = "BigPool", LaneNumber = 1, DayOfWeek = "Tuesday", TimeSlot = "18:00 - 18:45", Activity = "KidsSwimming", Occupancy = 2, MaxCapacity = 10, Instructor = "Мельникова О.В.", Trainer = "Матвей Ярошевич, София Гриневич" },
            new PoolSession { Id = 15, PoolType = "BigPool", LaneNumber = 10, DayOfWeek = "Tuesday", TimeSlot = "19:15 - 20:00", Activity = "AdultsSwimming", Occupancy = 3, MaxCapacity = 8, Instructor = "Мельникова О.В.", Trainer = "Дмитрий Богданович, Татьяна Литвинчук, Артём Громов" },

            new PoolSession { Id = 16, PoolType = "BigPool", LaneNumber = 3, DayOfWeek = "Wednesday", TimeSlot = "09:15 - 10:00", Activity = "FreeSwim", Occupancy = 2, MaxCapacity = 8, Trainer = "Дарья Лебедева, Никита Волков" },
            new PoolSession { Id = 17, PoolType = "BigPool", LaneNumber = 4, DayOfWeek = "Wednesday", TimeSlot = "15:30 - 16:15", Activity = "StudentSection", Occupancy = 4, MaxCapacity = 10, Instructor = "Скорина А.А.", Trainer = "Максим Савчук, Илья Кравчук, Анастасия Ковалёва, Владислав Мороз" },
            new PoolSession { Id = 18, PoolType = "BigPool", LaneNumber = 6, DayOfWeek = "Wednesday", TimeSlot = "18:00 - 18:45", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Сергей Мельник, Ольга Карпович, Вероника Пашкевич" },

            new PoolSession { Id = 19, PoolType = "BigPool", LaneNumber = 1, DayOfWeek = "Thursday", TimeSlot = "16:45 - 17:30", Activity = "KidsSwimming", Occupancy = 3, MaxCapacity = 10, Instructor = "Мельникова О.В.", Trainer = "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" },
            new PoolSession { Id = 20, PoolType = "BigPool", LaneNumber = 10, DayOfWeek = "Thursday", TimeSlot = "19:15 - 20:00", Activity = "AdultsSwimming", Occupancy = 3, MaxCapacity = 8, Instructor = "Мельникова О.В.", Trainer = "Татьяна Литвинчук, Елена Жук, Дмитрий Богданович" },
            new PoolSession { Id = 21, PoolType = "BigPool", LaneNumber = 4, DayOfWeek = "Thursday", TimeSlot = "18:00 - 18:45", Activity = "FreeSwim", Occupancy = 2, MaxCapacity = 8, Trainer = "Екатерина Новик, Полина Соколова" },

            new PoolSession { Id = 22, PoolType = "BigPool", LaneNumber = 2, DayOfWeek = "Friday", TimeSlot = "13:00 - 13:45", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Артём Громов, Сергей Мельник, Максим Савчук" },
            new PoolSession { Id = 23, PoolType = "BigPool", LaneNumber = 5, DayOfWeek = "Friday", TimeSlot = "18:00 - 18:45", Activity = "FreeSwim", Occupancy = 4, MaxCapacity = 8, Trainer = "Дарья Лебедева, Владислав Мороз, Никита Волков, Вероника Пашкевич" },
            new PoolSession { Id = 24, PoolType = "BigPool", LaneNumber = 9, DayOfWeek = "Friday", TimeSlot = "16:45 - 17:30", Activity = "PrivateHire", Occupancy = 1, MaxCapacity = 1, Instructor = "Аренда: ОАО Пинскдрев" },

            new PoolSession { Id = 25, PoolType = "BigPool", LaneNumber = 1, DayOfWeek = "Saturday", TimeSlot = "09:15 - 10:00", Activity = "KidsSwimming", Occupancy = 3, MaxCapacity = 10, Instructor = "Беленко В.Н.", Trainer = "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" },
            new PoolSession { Id = 26, PoolType = "BigPool", LaneNumber = 3, DayOfWeek = "Saturday", TimeSlot = "09:15 - 10:00", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Татьяна Литвинчук, Дмитрий Богданович, Ольга Карпович" },
            new PoolSession { Id = 27, PoolType = "BigPool", LaneNumber = 5, DayOfWeek = "Saturday", TimeSlot = "15:30 - 16:15", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Илья Кравчук, Анастасия Ковалёва, Екатерина Новик" },
            new PoolSession { Id = 28, PoolType = "BigPool", LaneNumber = 10, DayOfWeek = "Saturday", TimeSlot = "18:00 - 18:45", Activity = "AdultsSwimming", Occupancy = 2, MaxCapacity = 8, Instructor = "Мельникова О.В.", Trainer = "Елена Жук, Артём Громов" },

            new PoolSession { Id = 29, PoolType = "BigPool", LaneNumber = 4, DayOfWeek = "Sunday", TimeSlot = "09:15 - 10:00", Activity = "FreeSwim", Occupancy = 2, MaxCapacity = 8, Trainer = "Полина Соколова, Вероника Пашкевич" },
            new PoolSession { Id = 30, PoolType = "BigPool", LaneNumber = 6, DayOfWeek = "Sunday", TimeSlot = "13:00 - 13:45", Activity = "FreeSwim", Occupancy = 3, MaxCapacity = 8, Trainer = "Максим Савчук, Дарья Лебедева, Сергей Мельник" },

            new PoolSession { Id = 31, PoolType = "SmallPool", LaneNumber = 1, DayOfWeek = "Monday", TimeSlot = "16:45 - 17:30", Activity = "KidsSwimming", Occupancy = 0, MaxCapacity = 8, Instructor = "Мельникова О.В." },
            new PoolSession { Id = 32, PoolType = "SmallPool", LaneNumber = 2, DayOfWeek = "Monday", TimeSlot = "18:00 - 18:45", Activity = "ParentChild", Occupancy = 0, MaxCapacity = 6, Instructor = "Совместный сеанс (3+ лет)" },
            new PoolSession { Id = 33, PoolType = "SmallPool", LaneNumber = 3, DayOfWeek = "Saturday", TimeSlot = "13:00 - 13:45", Activity = "ParentChild", Occupancy = 0, MaxCapacity = 6, Instructor = "Совместный сеанс (3+ лет)" },
            new PoolSession { Id = 34, PoolType = "SmallPool", LaneNumber = 4, DayOfWeek = "Tuesday", TimeSlot = "18:00 - 18:45", Activity = "AdultsSwimming", Occupancy = 0, MaxCapacity = 8, Instructor = "Скорина А.А." }
        );
    }
}