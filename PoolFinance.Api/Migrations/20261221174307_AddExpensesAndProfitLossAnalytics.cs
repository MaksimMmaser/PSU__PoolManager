using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoolFinance.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddExpensesAndProfitLossAnalytics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    PoolZone = table.Column<string>(type: "text", nullable: false),
                    Vendor = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ExpenseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Expenses",
                columns: new[] { "Id", "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Status", "Title", "Vendor" },
                values: new object[,]
                {
                    { 1, 4350.00m, "Зарплаты и ФСЗН", "Оплата труда тренерско-преподавательского состава секций плавания за расчётный период.", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Paid", "Зарплата тренеров и инструкторов (+ ФСЗН 34%)", "Мельникова О.В., Скорина А.А., Беленко В.Н." },
                    { 2, 5400.00m, "Зарплаты и ФСЗН", "Фонд оплаты труда административного, медицинского и инженерно-технического персонала.", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Paid", "Зарплата техслужбы водоподготовки, КИПиА и кассы (+ ФСЗН)", "Администратор, кассиры, техник ВКХ, инженер КИПиА" },
                    { 3, 4820.00m, "Коммунальные услуги", "Подогрев 2750 м³ воды в чаше 50×25 м и отопление зала по тарифу для бюджетных организаций.", new DateTime(2026, 12, 16, 11, 0, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Paid", "Теплоснабжение и подогрев воды 27.4°C (229.27 BYN/Гкал)", "РУП «Брестэнерго»" },
                    { 4, 2150.00m, "Коммунальные услуги", "Круглосуточная циркуляция воды через песчано-гравийные фильтры, осушители воздуха и освещение.", new DateTime(2026, 12, 17, 11, 30, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Paid", "Электроэнергия: насосы фильтрации 24/7, вентиляция и свет", "РУП «Брестэнерго» (Пинские электросети)" },
                    { 5, 1180.00m, "Коммунальные услуги", "Компенсация испарения, обратная промывка фильтров водоподготовки и душевые раздевалок.", new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Paid", "Водоснабжение и водоотведение (подпитка и промывка фильтров)", "КПУП «Пинскводоканал»" },
                    { 6, 1240.00m, "Химия и водоподготовка", "Обеззараживание и поддержание нормативного уровня свободного хлора (0.3–0.5 мг/л) и pH (7.2–7.6).", new DateTime(2026, 12, 18, 14, 0, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Paid", "Реагенты: жидкий гипохлорит натрия («Дельхлор»), коагулянт, pH-", "ЗАО «БелАсептика» / ООО «Акваполис»" },
                    { 7, 3900.00m, "Капремонт и ТО", "Этап капитального ремонта чаши малого спортивного бассейна 25 м и переливных лотков.", new DateTime(2026, 12, 19, 13, 0, 0, 0, DateTimeKind.Utc), "Малый бассейн (25 м)", "Paid", "Плановый капремонт малого бассейна (гидроизоляция и плитка)", "ОАО «Стройтрест №2» (г. Пинск)" },
                    { 8, 780.00m, "Капремонт и ТО", "Калибровка электродов КИПиА, чистка пластинчатого теплообменника и проверка задвижек.", new DateTime(2026, 12, 20, 11, 0, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Paid", "Текущее ТО автоматики дозирования хлора и теплообменника", "ЧТУП «Праймпул Сервис»" },
                    { 9, 340.00m, "Химия и водоподготовка", "Микробиологический и химический анализ проб воды чаши и смывов с поверхностей.", new DateTime(2026, 12, 21, 9, 30, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Paid", "Лабораторный санитарно-эпидемиологический контроль воды", "ГУ «Пинский зональный ЦГиЭ»" },
                    { 10, 420.00m, "Прочее", "Расходные материалы для санитарной обработки обходных дорожек, душевых и медпункта.", new DateTime(2026, 12, 21, 12, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Paid", "Хозинвентарь, дезсредства для раздевалок и аптечка медпункта", "РУП «Брестская фармация» / Хозтовары" }
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem", "Status" },
                values: new object[,]
                {
                    { 20151, 4200.00m, null, "СДЮШОР г. Пинск (договор аренды)", new DateTime(2026, 12, 15, 11, 0, 0, 0, DateTimeKind.Utc), "Card", null, "Аренда дорожек организациями", "Completed" },
                    { 20152, 5800.00m, null, "ПолесГУ (учебные часы и секции)", new DateTime(2026, 12, 16, 14, 0, 0, 0, DateTimeKind.Utc), "Card", null, "Студенческие секции и учебные часы", "Completed" },
                    { 20153, 2720.00m, null, "ОАО «Пинскдрев» (корпоратив)", new DateTime(2026, 12, 17, 12, 0, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20154, 1850.00m, null, "ГУО «Гимназия №2 г. Пинска»", new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Utc), "Card", 9, "Обучение плаванию (дети) — 4 посещения", "Completed" },
                    { 20155, 3950.00m, null, "Касса УСК «Волна» (сводная за субботу)", new DateTime(2026, 12, 19, 19, 30, 0, 0, DateTimeKind.Utc), "Cash", 1, "Большой бассейн (25×50 м) — Разовое", "Completed" },
                    { 20156, 3400.00m, null, "Касса УСК «Волна» (сводная за воскресенье)", new DateTime(2026, 12, 20, 19, 30, 0, 0, DateTimeKind.Utc), "Card", 2, "Большой бассейн — Абонемент (4 посещения)", "Completed" },
                    { 20157, 3300.00m, null, "ОАО «Кузлитмаш» (оздоровление)", new DateTime(2026, 12, 21, 14, 15, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20151);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20152);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20153);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20154);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20155);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20156);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20157);
        }
    }
}
