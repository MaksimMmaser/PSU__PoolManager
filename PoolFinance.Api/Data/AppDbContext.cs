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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var seedDate = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

        // 1. Услуги плавательного комплекса ПолесГУ (г. Пинск)
        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                Id = 1,
                Title = "Большой бассейн (25×50 м) — Разовое",
                Price = 8.50m,
                Duration = "45 мин",
                VisitsLimit = 1,
                Category = "Разовое посещение",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Разовое посещение плавательного бассейна 25×50 м, время плавания 45 мин."
            },
            new Service
            {
                Id = 2,
                Title = "Большой бассейн — Абонемент (4 посещения)",
                Price = 34.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 4,
                Category = "Абонемент",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Абонемент на 4 посещения большого бассейна. Срок действия — 6 месяцев со дня приобретения."
            },
            new Service
            {
                Id = 3,
                Title = "Большой бассейн — Абонемент (8 посещений)",
                Price = 68.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 8,
                Category = "Абонемент",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Абонемент на 8 посещений большого бассейна. Срок действия — 6 месяцев со дня приобретения."
            },
            new Service
            {
                Id = 4,
                Title = "Малый бассейн — Разовое посещение",
                Price = 6.00m,
                Duration = "45 мин",
                VisitsLimit = 1,
                Category = "Разовое посещение",
                PoolZone = "Малый бассейн",
                IsAvailable = false,
                Description = "Разовое посещение малого спортивного бассейна (45 мин). Временно закрыт на плановый ремонт."
            },
            new Service
            {
                Id = 5,
                Title = "Малый бассейн — Абонемент (4 посещения)",
                Price = 24.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 4,
                Category = "Абонемент",
                PoolZone = "Малый бассейн",
                IsAvailable = false,
                Description = "Абонемент на 4 посещения малого бассейна (срок 6 мес.). Временно закрыт на плановый ремонт."
            },
            new Service
            {
                Id = 6,
                Title = "Малый бассейн — Абонемент (8 посещений)",
                Price = 48.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 8,
                Category = "Абонемент",
                PoolZone = "Малый бассейн",
                IsAvailable = false,
                Description = "Абонемент на 8 посещений малого бассейна (срок 6 мес.). Временно закрыт на плановый ремонт."
            },
            new Service
            {
                Id = 7,
                Title = "Совместное посещение (ребёнок + взрослый)",
                Price = 11.40m,
                Duration = "45 мин",
                VisitsLimit = 1,
                Category = "Совместный сеанс",
                PoolZone = "Малый бассейн",
                IsAvailable = false,
                Description = "Разовое совместное посещение малого бассейна (ребёнок с 3 лет + 1 взрослый, 45 мин). Плановый ремонт."
            },
            new Service
            {
                Id = 8,
                Title = "Обучение плаванию (дети) — Разовое",
                Price = 11.00m,
                Duration = "45 мин",
                VisitsLimit = 1,
                Category = "Обучение плаванию",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Групповое занятие с тренером ПолесГУ (Мельникова О.В., Скорина А.А., Беленко В.Н.)."
            },
            new Service
            {
                Id = 9,
                Title = "Обучение плаванию (дети) — 4 посещения",
                Price = 44.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 4,
                Category = "Обучение плаванию",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Абонемент в детскую группу обучения плаванию (тренер Мельникова О.В.). Срок действия — 6 месяцев."
            },
            new Service
            {
                Id = 10,
                Title = "Обучение плаванию (дети) — 8 посещений",
                Price = 88.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 8,
                Category = "Обучение плаванию",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Абонемент в детскую группу обучения плаванию (тренер Мельникова О.В.). Срок действия — 6 месяцев."
            },
            new Service
            {
                Id = 11,
                Title = "Обучение плаванию (взрослые) — Разовое",
                Price = 16.00m,
                Duration = "45 мин",
                VisitsLimit = 1,
                Category = "Обучение плаванию",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Обучение плаванию в группе для взрослых (тренер Мельникова О.В.)."
            },
            new Service
            {
                Id = 12,
                Title = "Обучение плаванию (взрослые) — 4 посещения",
                Price = 64.00m,
                Duration = "6 мес. (сеанс 45 мин)",
                VisitsLimit = 4,
                Category = "Обучение плаванию",
                PoolZone = "Большой бассейн (25×50 м)",
                IsAvailable = true,
                Description = "Абонемент на обучение плаванию в группе для взрослых (тренер Мельникова О.В.). Срок действия — 6 месяцев."
            }
        );

        // 2. Реальные клиенты, которые записаны на дорожки
        modelBuilder.Entity<Client>().HasData(
            new Client { Id = 1, FullName = "Максим Савчук", Category = "Students PGU", Phone = "+375 29 612-34-11", VisitsLeft = 7, CreatedAt = seedDate },
            new Client { Id = 2, FullName = "Дарья Лебедева", Category = "Students PGU", Phone = "+375 33 345-78-22", VisitsLeft = 6, CreatedAt = seedDate },
            new Client { Id = 3, FullName = "Илья Кравчук", Category = "Students PGU", Phone = "+375 29 721-90-45", VisitsLeft = 5, CreatedAt = seedDate },
            new Client { Id = 4, FullName = "Анастасия Ковалёва", Category = "Students PGU", Phone = "+375 44 512-18-90", VisitsLeft = 4, CreatedAt = seedDate },
            new Client { Id = 5, FullName = "Владислав Мороз", Category = "Students PGU", Phone = "+375 29 884-12-03", VisitsLeft = 8, CreatedAt = seedDate },
            new Client { Id = 6, FullName = "Екатерина Новик", Category = "Students PGU", Phone = "+375 33 601-44-19", VisitsLeft = 3, CreatedAt = seedDate },
            new Client { Id = 7, FullName = "Никита Волков", Category = "Students PGU", Phone = "+375 29 550-29-87", VisitsLeft = 6, CreatedAt = seedDate },
            new Client { Id = 8, FullName = "Полина Соколова", Category = "Students PGU", Phone = "+375 44 772-65-30", VisitsLeft = 7, CreatedAt = seedDate },
            new Client { Id = 9, FullName = "Артём Громов", Category = "Staff PGU", Phone = "+375 29 633-14-52", VisitsLeft = 5, CreatedAt = seedDate },
            new Client { Id = 10, FullName = "Ольга Карпович", Category = "Staff PGU", Phone = "+375 29 790-81-16", VisitsLeft = 4, CreatedAt = seedDate },
            new Client { Id = 11, FullName = "Сергей Мельник", Category = "Staff PGU", Phone = "+375 44 318-27-64", VisitsLeft = 6, CreatedAt = seedDate },
            new Client { Id = 12, FullName = "Елена Жук", Category = "Staff PGU", Phone = "+375 33 412-55-08", VisitsLeft = 3, CreatedAt = seedDate },
            new Client { Id = 13, FullName = "Дмитрий Богданович", Category = "External", Phone = "+375 29 645-93-21", VisitsLeft = 2, CreatedAt = seedDate },
            new Client { Id = 14, FullName = "Татьяна Литвинчук", Category = "External", Phone = "+375 44 820-11-47", VisitsLeft = 5, CreatedAt = seedDate },
            new Client { Id = 15, FullName = "Матвей Ярошевич", Category = "External", Phone = "+375 29 508-76-33", VisitsLeft = 7, CreatedAt = seedDate },
            new Client { Id = 16, FullName = "София Гриневич", Category = "External", Phone = "+375 33 915-02-84", VisitsLeft = 6, CreatedAt = seedDate },
            new Client { Id = 17, FullName = "Кирилл Демьянюк", Category = "External", Phone = "+375 29 734-61-09", VisitsLeft = 4, CreatedAt = seedDate },
            new Client { Id = 18, FullName = "Вероника Пашкевич", Category = "External", Phone = "+375 44 629-48-15", VisitsLeft = 3, CreatedAt = seedDate }
        );

        // 3. Транзакции (индивидуальные клиенты + групповые/организационные оплаты)
        modelBuilder.Entity<Transaction>().HasData(
            new Transaction { Id = 20141, ClientId = 1, ClientName = "Максим Савчук", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 16, 10, 15, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20142, ClientId = 15, ClientName = "Матвей Ярошевич", ServiceId = 10, ServiceItem = "Обучение плаванию (дети) — 8 посещений", Amount = 88.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 17, 14, 20, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20143, ClientId = 9, ClientName = "Артём Громов", ServiceId = 2, ServiceItem = "Большой бассейн — Абонемент (4 посещения)", Amount = 34.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 18, 9, 40, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20144, ClientId = 13, ClientName = "Дмитрий Богданович", ServiceId = 12, ServiceItem = "Обучение плаванию (взрослые) — 4 посещения", Amount = 64.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 18, 17, 10, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20145, ClientId = 2, ClientName = "Дарья Лебедева", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 19, 11, 5, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20146, ClientId = 16, ClientName = "София Гриневич", ServiceId = 9, ServiceItem = "Обучение плаванию (дети) — 4 посещения", Amount = 44.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 19, 15, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20147, ClientId = 14, ClientName = "Татьяна Литвинчук", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Amount = 8.50m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 20, 12, 45, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20148, ClientId = 11, ClientName = "Сергей Мельник", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 20, 16, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20149, ClientId = 5, ClientName = "Владислав Мороз", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Amount = 68.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 21, 9, 10, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20150, ClientId = 18, ClientName = "Вероника Пашкевич", ServiceId = 11, ServiceItem = "Обучение плаванию (взрослые) — Разовое", Amount = 16.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 21, 13, 25, 0, DateTimeKind.Utc) },
            // Групповые и корпоративные поступления УСК «Волна» ПолесГУ
            new Transaction { Id = 20151, ClientId = null, ClientName = "СДЮШОР г. Пинск (договор аренды)", ServiceId = null, ServiceItem = "Аренда дорожек организациями", Amount = 4200.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 15, 11, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20152, ClientId = null, ClientName = "ПолесГУ (учебные часы и секции)", ServiceId = null, ServiceItem = "Студенческие секции и учебные часы", Amount = 5800.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 16, 14, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20153, ClientId = null, ClientName = "ОАО «Пинскдрев» (корпоратив)", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Amount = 2720.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20154, ClientId = null, ClientName = "ГУО «Гимназия №2 г. Пинска»", ServiceId = 9, ServiceItem = "Обучение плаванию (дети) — 4 посещения", Amount = 1850.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 18, 15, 0, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20155, ClientId = null, ClientName = "Касса УСК «Волна» (сводная за субботу)", ServiceId = 1, ServiceItem = "Большой бассейн (25×50 м) — Разовое", Amount = 3950.00m, PaymentMethod = "Cash", Status = "Completed", CreatedAt = new DateTime(2026, 12, 19, 19, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20156, ClientId = null, ClientName = "Касса УСК «Волна» (сводная за воскресенье)", ServiceId = 2, ServiceItem = "Большой бассейн — Абонемент (4 посещения)", Amount = 3400.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 20, 19, 30, 0, DateTimeKind.Utc) },
            new Transaction { Id = 20157, ClientId = null, ClientName = "ОАО «Кузлитмаш» (оздоровление)", ServiceId = 3, ServiceItem = "Большой бассейн — Абонемент (8 посещений)", Amount = 3300.00m, PaymentMethod = "Card", Status = "Completed", CreatedAt = new DateTime(2026, 12, 21, 14, 15, 0, DateTimeKind.Utc) }
        );

        // 4. Расходы плавательного комплекса ПолесГУ (коммуналка, ФОТ, капремонт, химия)
        modelBuilder.Entity<Expense>().HasData(
            new Expense
            {
                Id = 1,
                Title = "Зарплата тренеров и инструкторов (+ ФСЗН 34%)",
                Category = "Зарплаты и ФСЗН",
                Amount = 4350.00m,
                PoolZone = "Весь комплекс УСК «Волна»",
                Vendor = "Мельникова О.В., Скорина А.А., Беленко В.Н.",
                Description = "Оплата труда тренерско-преподавательского состава секций плавания за расчётный период.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 2,
                Title = "Зарплата техслужбы водоподготовки, КИПиА и кассы (+ ФСЗН)",
                Category = "Зарплаты и ФСЗН",
                Amount = 5400.00m,
                PoolZone = "Весь комплекс УСК «Волна»",
                Vendor = "Администратор, кассиры, техник ВКХ, инженер КИПиА",
                Description = "Фонд оплаты труда административного, медицинского и инженерно-технического персонала.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 3,
                Title = "Теплоснабжение и подогрев воды 27.4°C (229.27 BYN/Гкал)",
                Category = "Коммунальные услуги",
                Amount = 4820.00m,
                PoolZone = "Большой бассейн (50 м)",
                Vendor = "РУП «Брестэнерго»",
                Description = "Подогрев 2750 м³ воды в чаше 50×25 м и отопление зала по тарифу для бюджетных организаций.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 16, 11, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 4,
                Title = "Электроэнергия: насосы фильтрации 24/7, вентиляция и свет",
                Category = "Коммунальные услуги",
                Amount = 2150.00m,
                PoolZone = "Большой бассейн (50 м)",
                Vendor = "РУП «Брестэнерго» (Пинские электросети)",
                Description = "Круглосуточная циркуляция воды через песчано-гравийные фильтры, осушители воздуха и освещение.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 17, 11, 30, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 5,
                Title = "Водоснабжение и водоотведение (подпитка и промывка фильтров)",
                Category = "Коммунальные услуги",
                Amount = 1180.00m,
                PoolZone = "Весь комплекс УСК «Волна»",
                Vendor = "КПУП «Пинскводоканал»",
                Description = "Компенсация испарения, обратная промывка фильтров водоподготовки и душевые раздевалок.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 6,
                Title = "Реагенты: жидкий гипохлорит натрия («Дельхлор»), коагулянт, pH-",
                Category = "Химия и водоподготовка",
                Amount = 1240.00m,
                PoolZone = "Большой бассейн (50 м)",
                Vendor = "ЗАО «БелАсептика» / ООО «Акваполис»",
                Description = "Обеззараживание и поддержание нормативного уровня свободного хлора (0.3–0.5 мг/л) и pH (7.2–7.6).",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 18, 14, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 7,
                Title = "Плановый капремонт малого бассейна (гидроизоляция и плитка)",
                Category = "Капремонт и ТО",
                Amount = 3900.00m,
                PoolZone = "Малый бассейн (25 м)",
                Vendor = "ОАО «Стройтрест №2» (г. Пинск)",
                Description = "Этап капитального ремонта чаши малого спортивного бассейна 25 м и переливных лотков.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 19, 13, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 8,
                Title = "Текущее ТО автоматики дозирования хлора и теплообменника",
                Category = "Капремонт и ТО",
                Amount = 780.00m,
                PoolZone = "Большой бассейн (50 м)",
                Vendor = "ЧТУП «Праймпул Сервис»",
                Description = "Калибровка электродов КИПиА, чистка пластинчатого теплообменника и проверка задвижек.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 20, 11, 0, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 9,
                Title = "Лабораторный санитарно-эпидемиологический контроль воды",
                Category = "Химия и водоподготовка",
                Amount = 340.00m,
                PoolZone = "Весь комплекс УСК «Волна»",
                Vendor = "ГУ «Пинский зональный ЦГиЭ»",
                Description = "Микробиологический и химический анализ проб воды чаши и смывов с поверхностей.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 21, 9, 30, 0, DateTimeKind.Utc)
            },
            new Expense
            {
                Id = 10,
                Title = "Хозинвентарь, дезсредства для раздевалок и аптечка медпункта",
                Category = "Прочее",
                Amount = 420.00m,
                PoolZone = "Весь комплекс УСК «Волна»",
                Vendor = "РУП «Брестская фармация» / Хозтовары",
                Description = "Расходные материалы для санитарной обработки обходных дорожек, душевых и медпункта.",
                Status = "Paid",
                ExpenseDate = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc)
            }
        );

        // 5. Расписание бассейнов ПолесГУ (каждый записанный в Trainer — реальный клиент из таблицы Clients!)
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