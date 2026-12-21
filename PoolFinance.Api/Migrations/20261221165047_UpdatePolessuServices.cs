using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoolFinance.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePolessuServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Services",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "Services",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PoolZone",
                table: "Services",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Category", "Description", "Duration", "IsAvailable", "PoolZone", "Price", "Title" },
                values: new object[] { "Разовое посещение", "Разовое посещение плавательного бассейна 25×50 м, время плавания 45 мин.", "45 мин", true, "Большой бассейн (25×50 м)", 8.50m, "Большой бассейн (25×50 м) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "Description", "Duration", "IsAvailable", "PoolZone", "Price", "Title", "VisitsLimit" },
                values: new object[] { "Абонемент", "Абонемент на 4 посещения большого бассейна. Срок действия — 6 месяцев со дня приобретения.", "6 мес. (сеанс 45 мин)", true, "Большой бассейн (25×50 м)", 34.00m, "Большой бассейн — Абонемент (4 посещения)", 4 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Category", "Description", "Duration", "IsAvailable", "PoolZone", "Price", "Title", "VisitsLimit" },
                values: new object[] { "Абонемент", "Абонемент на 8 посещений большого бассейна. Срок действия — 6 месяцев со дня приобретения.", "6 мес. (сеанс 45 мин)", true, "Большой бассейн (25×50 м)", 68.00m, "Большой бассейн — Абонемент (8 посещений)", 8 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Category", "Description", "Duration", "IsAvailable", "PoolZone", "Price", "Title" },
                values: new object[] { "Разовое посещение", "Разовое посещение малого спортивного бассейна (45 мин). Временно закрыт на плановый ремонт.", "45 мин", false, "Малый бассейн", 6.00m, "Малый бассейн — Разовое посещение" });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Category", "Description", "Duration", "IsAvailable", "PoolZone", "Price", "Title", "VisitsLimit" },
                values: new object[,]
                {
                    { 5, "Абонемент", "Абонемент на 4 посещения малого бассейна (срок 6 мес.). Временно закрыт на плановый ремонт.", "6 мес. (сеанс 45 мин)", false, "Малый бассейн", 24.00m, "Малый бассейн — Абонемент (4 посещения)", 4 },
                    { 6, "Абонемент", "Абонемент на 8 посещений малого бассейна (срок 6 мес.). Временно закрыт на плановый ремонт.", "6 мес. (сеанс 45 мин)", false, "Малый бассейн", 48.00m, "Малый бассейн — Абонемент (8 посещений)", 8 },
                    { 7, "Совместный сеанс", "Разовое совместное посещение малого бассейна (ребёнок с 3 лет + 1 взрослый, 45 мин). Плановый ремонт.", "45 мин", false, "Малый бассейн", 11.40m, "Совместное посещение (ребёнок + взрослый)", 1 },
                    { 8, "Обучение плаванию", "Групповое занятие с тренером ПолесГУ (Мельникова О.В., Скорина А.А., Беленко В.Н.).", "45 мин", true, "Большой бассейн (25×50 м)", 11.00m, "Обучение плаванию (дети) — Разовое", 1 },
                    { 9, "Обучение плаванию", "Абонемент в детскую группу обучения плаванию (тренер Мельникова О.В.). Срок действия — 6 месяцев.", "6 мес. (сеанс 45 мин)", true, "Большой бассейн (25×50 м)", 44.00m, "Обучение плаванию (дети) — 4 посещения", 4 },
                    { 10, "Обучение плаванию", "Абонемент в детскую группу обучения плаванию (тренер Мельникова О.В.). Срок действия — 6 месяцев.", "6 мес. (сеанс 45 мин)", true, "Большой бассейн (25×50 м)", 88.00m, "Обучение плаванию (дети) — 8 посещений", 8 },
                    { 11, "Обучение плаванию", "Обучение плаванию в группе для взрослых (тренер Мельникова О.В.).", "45 мин", true, "Большой бассейн (25×50 м)", 16.00m, "Обучение плаванию (взрослые) — Разовое", 1 },
                    { 12, "Обучение плаванию", "Абонемент на обучение плаванию в группе для взрослых (тренер Мельникова О.В.). Срок действия — 6 месяцев.", "6 мес. (сеанс 45 мин)", true, "Большой бассейн (25×50 м)", 64.00m, "Обучение плаванию (взрослые) — 4 посещения", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "Services");

            migrationBuilder.DropColumn(
                name: "PoolZone",
                table: "Services");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Duration", "Price", "Title" },
                values: new object[] { "Разовое посещение", "45 min", 7.50m, "Single Entry" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Duration", "Price", "Title", "VisitsLimit" },
                values: new object[] { "Абонемент на 8 посещений", "1 month", 45.00m, "8 Visits Subscr.", 8 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Duration", "Price", "Title", "VisitsLimit" },
                values: new object[] { "Групповое занятие", "60 min", 12.00m, "AquaAerobics", 1 });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "Duration", "Price", "Title" },
                values: new object[] { "Аренда дорожки", "60 min", 35.00m, "Pool Lane Hire" });
        }
    }
}
