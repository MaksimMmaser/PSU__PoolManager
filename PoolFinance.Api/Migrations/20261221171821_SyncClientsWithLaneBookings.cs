using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoolFinance.Api.Migrations
{
    /// <inheritdoc />
    public partial class SyncClientsWithLaneBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20128);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20134);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20135);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20137);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20139);

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "FullName", "Phone", "VisitsLeft" },
                values: new object[] { new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Максим Савчук", "+375 29 612-34-11", 7 });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "CreatedAt", "FullName", "Phone", "VisitsLeft" },
                values: new object[] { "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Дарья Лебедева", "+375 33 345-78-22", 6 });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Category", "CreatedAt", "Email", "FullName", "Phone", "VisitsLeft" },
                values: new object[,]
                {
                    { 3, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Илья Кравчук", "+375 29 721-90-45", 5 },
                    { 4, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анастасия Ковалёва", "+375 44 512-18-90", 4 },
                    { 5, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Владислав Мороз", "+375 29 884-12-03", 8 },
                    { 6, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Екатерина Новик", "+375 33 601-44-19", 3 },
                    { 7, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Никита Волков", "+375 29 550-29-87", 6 },
                    { 8, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Полина Соколова", "+375 44 772-65-30", 7 },
                    { 9, "Staff PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Артём Громов", "+375 29 633-14-52", 5 },
                    { 10, "Staff PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Ольга Карпович", "+375 29 790-81-16", 4 },
                    { 11, "Staff PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Сергей Мельник", "+375 44 318-27-64", 6 },
                    { 12, "Staff PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Елена Жук", "+375 33 412-55-08", 3 },
                    { 13, "External", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Дмитрий Богданович", "+375 29 645-93-21", 2 },
                    { 14, "External", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Татьяна Литвинчук", "+375 44 820-11-47", 5 },
                    { 15, "External", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Матвей Ярошевич", "+375 29 508-76-33", 7 },
                    { 16, "External", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "София Гриневич", "+375 33 915-02-84", 6 },
                    { 17, "External", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кирилл Демьянюк", "+375 29 734-61-09", 4 },
                    { 18, "External", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вероника Пашкевич", "+375 44 629-48-15", 3 }
                });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, "Максим Савчук, Дарья Лебедева, Илья Кравчук, Анастасия Ковалёва, Владислав Мороз" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Артём Громов, Ольга Карпович, Дмитрий Богданович" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Сергей Мельник, Татьяна Литвинчук" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Екатерина Новик, Никита Волков, Елена Жук" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Полина Соколова, Вероника Пашкевич, Дмитрий Богданович" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, "Максим Савчук, Артём Громов, Татьяна Литвинчук, Сергей Мельник" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Дарья Лебедева, Владислав Мороз" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, "Илья Кравчук, Анастасия Ковалёва, Екатерина Новик, Никита Волков, Полина Соколова" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Ольга Карпович, Елена Жук" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Максим Савчук, Сергей Мельник, Вероника Пашкевич" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Матвей Ярошевич, София Гриневич" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Дмитрий Богданович, Татьяна Литвинчук, Артём Громов" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Дарья Лебедева, Никита Волков" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, "Максим Савчук, Илья Кравчук, Анастасия Ковалёва, Владислав Мороз" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Сергей Мельник, Ольга Карпович, Вероника Пашкевич" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Татьяна Литвинчук, Елена Жук, Дмитрий Богданович" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Екатерина Новик, Полина Соколова" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Артём Громов, Сергей Мельник, Максим Савчук" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, "Дарья Лебедева, Владислав Мороз, Никита Волков, Вероника Пашкевич" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Матвей Ярошевич, София Гриневич, Кирилл Демьянюк" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Татьяна Литвинчук, Дмитрий Богданович, Ольга Карпович" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Илья Кравчук, Анастасия Ковалёва, Екатерина Новик" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Елена Жук, Артём Громов" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 2, "Полина Соколова, Вероника Пашкевич" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, "Максим Савчук, Дарья Лебедева, Сергей Мельник" });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem", "Status" },
                values: new object[,]
                {
                    { 20141, 68.00m, 1, "Максим Савчук", new DateTime(2026, 12, 16, 10, 15, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20145, 68.00m, 2, "Дарья Лебедева", new DateTime(2026, 12, 19, 11, 5, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20142, 88.00m, 15, "Матвей Ярошевич", new DateTime(2026, 12, 17, 14, 20, 0, 0, DateTimeKind.Utc), "Card", 10, "Обучение плаванию (дети) — 8 посещений", "Completed" },
                    { 20143, 34.00m, 9, "Артём Громов", new DateTime(2026, 12, 18, 9, 40, 0, 0, DateTimeKind.Utc), "Cash", 2, "Большой бассейн — Абонемент (4 посещения)", "Completed" },
                    { 20144, 64.00m, 13, "Дмитрий Богданович", new DateTime(2026, 12, 18, 17, 10, 0, 0, DateTimeKind.Utc), "Card", 12, "Обучение плаванию (взрослые) — 4 посещения", "Completed" },
                    { 20146, 44.00m, 16, "София Гриневич", new DateTime(2026, 12, 19, 15, 30, 0, 0, DateTimeKind.Utc), "Cash", 9, "Обучение плаванию (дети) — 4 посещения", "Completed" },
                    { 20147, 8.50m, 14, "Татьяна Литвинчук", new DateTime(2026, 12, 20, 12, 45, 0, 0, DateTimeKind.Utc), "Cash", 1, "Большой бассейн (25×50 м) — Разовое", "Completed" },
                    { 20148, 68.00m, 11, "Сергей Мельник", new DateTime(2026, 12, 20, 16, 0, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20149, 68.00m, 5, "Владислав Мороз", new DateTime(2026, 12, 21, 9, 10, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20150, 16.00m, 18, "Вероника Пашкевич", new DateTime(2026, 12, 21, 13, 25, 0, 0, DateTimeKind.Utc), "Cash", 11, "Обучение плаванию (взрослые) — Разовое", "Completed" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20141);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20142);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20143);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20144);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20145);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20146);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20147);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20148);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20149);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20150);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "FullName", "Phone", "VisitsLeft" },
                values: new object[] { new DateTime(2026, 10, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Ivan Ivanov", null, 8 });

            migrationBuilder.UpdateData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Category", "CreatedAt", "FullName", "Phone", "VisitsLeft" },
                values: new object[] { "External", new DateTime(2026, 10, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Alex Petrov", null, 1 });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 8, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 9, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 6, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 7, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 10, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 8, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 3, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 10, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 6, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 7, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 6, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 9, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 7, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 8, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 6, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 5, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 6, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 4, null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Occupancy", "Trainer" },
                values: new object[] { 6, null });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem", "Status" },
                values: new object[,]
                {
                    { 20128, 7.50m, 2, "Alex Petrov", new DateTime(2026, 10, 15, 9, 45, 0, 0, DateTimeKind.Utc), "Cash", null, "Single Entry", "Completed" },
                    { 20134, 7.50m, 1, "Ivan Ivanov", new DateTime(2026, 10, 14, 7, 30, 0, 0, DateTimeKind.Utc), "Card", null, "8 Visits Subscr.", "Completed" },
                    { 20135, 45.00m, 2, "Alex Petrov", new DateTime(2026, 10, 15, 9, 45, 0, 0, DateTimeKind.Utc), "Cash", null, "8 Visits Entry", "Completed" },
                    { 20137, 7.50m, 2, "Alex Petrov", new DateTime(2026, 10, 15, 9, 45, 0, 0, DateTimeKind.Utc), "Cash", null, "Single Entry", "Completed" },
                    { 20139, 45.00m, 1, "Ivan Ivanov", new DateTime(2026, 10, 14, 11, 30, 0, 0, DateTimeKind.Utc), "Card", null, "8 Visits Subscr.", "Completed" }
                });
        }
    }
}
