using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoolFinance.Api.Migrations
{
    /// <inheritdoc />
    public partial class ScaleToPinskMonthlyData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "BudgetFundings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Source = table.Column<string>(type: "text", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric", nullable: false),
                    Purpose = table.Column<string>(type: "text", nullable: true),
                    FundingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetFundings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BudgetFundings",
                columns: new[] { "Id", "Amount", "FundingDate", "Purpose", "Source", "Title" },
                values: new object[,]
                {
                    { 1, 7600.00m, new DateTime(2026, 12, 5, 11, 0, 0, 0, DateTimeKind.Utc), "Компенсация затрат на содержание 50-метрового бассейна как социального объекта г. Пинска", "Республиканский бюджет", "Бюджетная субсидия на содержание УСК «Волна» (ФОТ и коммуналка)" },
                    { 2, 1450.00m, new DateTime(2026, 12, 10, 14, 0, 0, 0, DateTimeKind.Utc), "Покрытие сметы на гидроизоляцию и обновление плитки малой чаши 25 м", "Целевое финансирование", "Целевое финансирование ремонта малого спортивного бассейна" },
                    { 3, 5850.00m, new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Utc), "Возмещение расходов на обязательные учебные занятия студентов (не проходят через кассу)", "Бюджет ПолесГУ", "Финансирование ПолесГУ: учебные пары физвоспитания и студенческие секции" }
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "Category", "CreatedAt", "Email", "FullName", "Phone", "VisitsLeft" },
                values: new object[,]
                {
                    { 19, "External", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Абрамович", "+375 33 803-79-27", 1 },
                    { 20, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Белова", "+375 44 840-92-56", 2 },
                    { 21, "Students PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Василевский", "+375 29 877-16-85", 3 },
                    { 22, "Students PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Гончарова", "+375 33 914-29-25", 4 },
                    { 23, "Students PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Данилюк", "+375 44 951-42-54", 5 },
                    { 24, "Students PGU", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Егорова", "+375 29 988-55-83", 6 },
                    { 25, "Students PGU", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Жданов", "+375 33 126-68-23", 7 },
                    { 26, "Students PGU", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Калинина", "+375 44 163-81-52", 8 },
                    { 27, "Students PGU", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Иванов", "+375 29 200-94-81", 0 },
                    { 28, "Students PGU", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Козлова", "+375 33 237-18-21", 1 },
                    { 29, "Students PGU", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Климович", "+375 44 274-31-50", 2 },
                    { 30, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Лапицкая", "+375 29 311-44-79", 3 },
                    { 31, "Staff PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Кузьмич", "+375 33 348-57-19", 4 },
                    { 32, "Staff PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Михайлова", "+375 44 385-70-48", 5 },
                    { 33, "Staff PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Макаров", "+375 29 422-83-77", 6 },
                    { 34, "External", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Орлова", "+375 33 459-96-17", 7 },
                    { 35, "External", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Орлов", "+375 44 496-20-46", 8 },
                    { 36, "External", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Петрова", "+375 29 533-33-75", 0 },
                    { 37, "External", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Поляков", "+375 33 570-46-15", 1 },
                    { 38, "External", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Сафонова", "+375 44 607-59-44", 2 },
                    { 39, "External", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Тарасевич", "+375 29 644-72-73", 3 },
                    { 40, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Тихонова", "+375 33 681-85-13", 4 },
                    { 41, "Students PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Филиппов", "+375 44 718-98-42", 5 },
                    { 42, "Students PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Шевченко", "+375 29 755-22-71", 6 },
                    { 43, "Students PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Абрамович", "+375 33 792-35-11", 7 },
                    { 44, "Students PGU", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Белова", "+375 44 829-48-40", 8 },
                    { 45, "Students PGU", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Василевский", "+375 29 866-61-69", 0 },
                    { 46, "Students PGU", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Гончарова", "+375 33 903-74-98", 1 },
                    { 47, "Students PGU", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Данилюк", "+375 44 940-87-38", 2 },
                    { 48, "Students PGU", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Егорова", "+375 29 977-11-67", 3 },
                    { 49, "Students PGU", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Жданов", "+375 33 115-24-96", 4 },
                    { 50, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Калинина", "+375 44 152-37-36", 5 },
                    { 51, "Staff PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Иванов", "+375 29 189-50-65", 6 },
                    { 52, "Staff PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Козлова", "+375 33 226-63-94", 7 },
                    { 53, "Staff PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Климович", "+375 44 263-76-34", 8 },
                    { 54, "External", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Лапицкая", "+375 29 300-89-63", 0 },
                    { 55, "External", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Кузьмич", "+375 33 337-13-92", 1 },
                    { 56, "External", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Михайлова", "+375 44 374-26-32", 2 },
                    { 57, "External", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Макаров", "+375 29 411-39-61", 3 },
                    { 58, "External", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Орлова", "+375 33 448-52-90", 4 },
                    { 59, "External", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Петрович", "+375 44 485-65-30", 5 },
                    { 60, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Романова", "+375 29 522-78-59", 6 },
                    { 61, "Students PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Романов", "+375 33 559-91-88", 7 },
                    { 62, "Students PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Смирнова", "+375 44 596-15-28", 8 },
                    { 63, "Students PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Тарасевич", "+375 29 633-28-57", 0 },
                    { 64, "Students PGU", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Тихонова", "+375 33 670-41-86", 1 },
                    { 65, "Students PGU", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Филиппов", "+375 44 707-54-26", 2 },
                    { 66, "Students PGU", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Шевченко", "+375 29 744-67-55", 3 },
                    { 67, "Students PGU", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Абрамович", "+375 33 781-80-84", 4 },
                    { 68, "Students PGU", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Белова", "+375 44 818-93-24", 5 },
                    { 69, "Students PGU", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Василевский", "+375 29 855-17-53", 6 },
                    { 70, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Гончарова", "+375 33 892-30-82", 7 },
                    { 71, "Staff PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Данилюк", "+375 44 929-43-22", 8 },
                    { 72, "Staff PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Егорова", "+375 29 966-56-51", 0 },
                    { 73, "Staff PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Жданов", "+375 33 104-69-80", 1 },
                    { 74, "External", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Калинина", "+375 44 141-82-20", 2 },
                    { 75, "External", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Иванов", "+375 29 178-95-49", 3 },
                    { 76, "External", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Козлова", "+375 33 215-19-78", 4 },
                    { 77, "External", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Климович", "+375 44 252-32-18", 5 },
                    { 78, "External", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Лапицкая", "+375 29 289-45-47", 6 },
                    { 79, "External", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Лазарев", "+375 33 326-58-76", 7 },
                    { 80, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Николаева", "+375 44 363-71-16", 8 },
                    { 81, "Students PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Нестерович", "+375 29 400-84-45", 0 },
                    { 82, "Students PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Павлова", "+375 33 437-97-74", 1 },
                    { 83, "Students PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Петрович", "+375 44 474-21-14", 2 },
                    { 84, "Students PGU", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Романова", "+375 29 511-34-43", 3 },
                    { 85, "Students PGU", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Романов", "+375 33 548-47-72", 4 },
                    { 86, "Students PGU", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Смирнова", "+375 44 585-60-12", 5 },
                    { 87, "Students PGU", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Тарасевич", "+375 29 622-73-41", 6 },
                    { 88, "Students PGU", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Тихонова", "+375 33 659-86-70", 7 },
                    { 89, "Students PGU", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Филиппов", "+375 44 696-10-10", 8 },
                    { 90, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Шевченко", "+375 29 733-23-39", 0 },
                    { 91, "Staff PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Абрамович", "+375 33 770-36-68", 1 },
                    { 92, "Staff PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Белова", "+375 44 807-49-97", 2 },
                    { 93, "Staff PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Василевский", "+375 29 844-62-37", 3 },
                    { 94, "External", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Гончарова", "+375 33 881-75-66", 4 },
                    { 95, "External", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Данилюк", "+375 44 918-88-95", 5 },
                    { 96, "External", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Егорова", "+375 29 955-12-35", 6 },
                    { 97, "External", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Жданов", "+375 33 992-25-64", 7 },
                    { 98, "External", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Калинина", "+375 44 130-38-93", 8 },
                    { 99, "External", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Казаков", "+375 29 167-51-33", 0 },
                    { 100, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Кузнецова", "+375 33 204-64-62", 1 },
                    { 101, "Students PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Козлов", "+375 44 241-77-91", 2 },
                    { 102, "Students PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Маркова", "+375 29 278-90-31", 3 },
                    { 103, "Students PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Лазарев", "+375 33 315-14-60", 4 },
                    { 104, "Students PGU", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Николаева", "+375 44 352-27-89", 5 },
                    { 105, "Students PGU", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Нестерович", "+375 29 389-40-29", 6 },
                    { 106, "Students PGU", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Павлова", "+375 33 426-53-58", 7 },
                    { 107, "Students PGU", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Петрович", "+375 44 463-66-87", 8 },
                    { 108, "Students PGU", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Романова", "+375 29 500-79-27", 0 },
                    { 109, "Students PGU", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Романов", "+375 33 537-92-56", 1 },
                    { 110, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Смирнова", "+375 44 574-16-85", 2 },
                    { 111, "Staff PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Тарасевич", "+375 29 611-29-25", 3 },
                    { 112, "Staff PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Тихонова", "+375 33 648-42-54", 4 },
                    { 113, "Staff PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Филиппов", "+375 44 685-55-83", 5 },
                    { 114, "External", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Шевченко", "+375 29 722-68-23", 6 },
                    { 115, "External", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Абрамович", "+375 33 759-81-52", 7 },
                    { 116, "External", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Белова", "+375 44 796-94-81", 8 },
                    { 117, "External", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Василевский", "+375 29 833-18-21", 0 },
                    { 118, "External", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Гончарова", "+375 33 870-31-50", 1 },
                    { 119, "External", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Ермаков", "+375 44 907-44-79", 2 },
                    { 120, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Зуева", "+375 29 944-57-19", 3 },
                    { 121, "Students PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Зайцев", "+375 33 981-70-48", 4 },
                    { 122, "Students PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Ковалёва", "+375 44 119-83-77", 5 },
                    { 123, "Students PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Казаков", "+375 29 156-96-17", 6 },
                    { 124, "Students PGU", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Кузнецова", "+375 33 193-20-46", 7 },
                    { 125, "Students PGU", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Козлов", "+375 44 230-33-75", 8 },
                    { 126, "Students PGU", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Маркова", "+375 29 267-46-15", 0 },
                    { 127, "Students PGU", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Лазарев", "+375 33 304-59-44", 1 },
                    { 128, "Students PGU", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Николаева", "+375 44 341-72-73", 2 },
                    { 129, "Students PGU", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Нестерович", "+375 29 378-85-13", 3 },
                    { 130, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Павлова", "+375 33 415-98-42", 4 },
                    { 131, "Staff PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Петрович", "+375 44 452-22-71", 5 },
                    { 132, "Staff PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Романова", "+375 29 489-35-11", 6 },
                    { 133, "Staff PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Романов", "+375 33 526-48-40", 7 },
                    { 134, "External", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Смирнова", "+375 44 563-61-69", 8 },
                    { 135, "External", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Тарасевич", "+375 29 600-74-98", 0 },
                    { 136, "External", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Тихонова", "+375 33 637-87-38", 1 },
                    { 137, "External", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Филиппов", "+375 44 674-11-67", 2 },
                    { 138, "External", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Шевченко", "+375 29 711-24-96", 3 },
                    { 139, "External", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Баранов", "+375 33 748-37-36", 4 },
                    { 140, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Воронова", "+375 44 785-50-65", 5 },
                    { 141, "Students PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Голубев", "+375 29 822-63-94", 6 },
                    { 142, "Students PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Демидова", "+375 33 859-76-34", 7 },
                    { 143, "Students PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Ермаков", "+375 44 896-89-63", 8 },
                    { 144, "Students PGU", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Зуева", "+375 29 933-13-92", 0 },
                    { 145, "Students PGU", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Зайцев", "+375 33 970-26-32", 1 },
                    { 146, "Students PGU", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Ковалёва", "+375 44 108-39-61", 2 },
                    { 147, "Students PGU", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Казаков", "+375 29 145-52-90", 3 },
                    { 148, "Students PGU", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Кузнецова", "+375 33 182-65-30", 4 },
                    { 149, "Students PGU", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Козлов", "+375 44 219-78-59", 5 },
                    { 150, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Маркова", "+375 29 256-91-88", 6 },
                    { 151, "Staff PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Лазарев", "+375 33 293-15-28", 7 },
                    { 152, "Staff PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Николаева", "+375 44 330-28-57", 8 },
                    { 153, "Staff PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Нестерович", "+375 29 367-41-86", 0 },
                    { 154, "External", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Павлова", "+375 33 404-54-26", 1 },
                    { 155, "External", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Петрович", "+375 44 441-67-55", 2 },
                    { 156, "External", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Романова", "+375 29 478-80-84", 3 },
                    { 157, "External", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Романов", "+375 33 515-93-24", 4 },
                    { 158, "External", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Смирнова", "+375 44 552-17-53", 5 },
                    { 159, "External", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Ульянов", "+375 29 589-30-82", 6 },
                    { 160, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Фёдорова", "+375 33 626-43-22", 7 },
                    { 161, "Students PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Шевчук", "+375 44 663-56-51", 8 },
                    { 162, "Students PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Адамович", "+375 29 700-69-80", 0 },
                    { 163, "Students PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Баранов", "+375 33 737-82-20", 1 },
                    { 164, "Students PGU", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Воронова", "+375 44 774-95-49", 2 },
                    { 165, "Students PGU", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Голубев", "+375 29 811-19-78", 3 },
                    { 166, "Students PGU", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Демидова", "+375 33 848-32-18", 4 },
                    { 167, "Students PGU", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Ермаков", "+375 44 885-45-47", 5 },
                    { 168, "Students PGU", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Зуева", "+375 29 922-58-76", 6 },
                    { 169, "Students PGU", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Зайцев", "+375 33 959-71-16", 7 },
                    { 170, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Ковалёва", "+375 44 996-84-45", 8 },
                    { 171, "Staff PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Казаков", "+375 29 134-97-74", 0 },
                    { 172, "Staff PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Кузнецова", "+375 33 171-21-14", 1 },
                    { 173, "Staff PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Козлов", "+375 44 208-34-43", 2 },
                    { 174, "External", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Маркова", "+375 29 245-47-72", 3 },
                    { 175, "External", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Лазарев", "+375 33 282-60-12", 4 },
                    { 176, "External", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Николаева", "+375 44 319-73-41", 5 },
                    { 177, "External", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Нестерович", "+375 29 356-86-70", 6 },
                    { 178, "External", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Павлова", "+375 33 393-10-10", 7 },
                    { 179, "External", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Поляков", "+375 44 430-23-39", 8 },
                    { 180, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Сафонова", "+375 29 467-36-68", 0 },
                    { 181, "Students PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Сидоров", "+375 33 504-49-97", 1 },
                    { 182, "Students PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Соловьёва", "+375 44 541-62-37", 2 },
                    { 183, "Students PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Ульянов", "+375 29 578-75-66", 3 },
                    { 184, "Students PGU", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Фёдорова", "+375 33 615-88-95", 4 },
                    { 185, "Students PGU", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Шевчук", "+375 44 652-12-35", 5 },
                    { 186, "Students PGU", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Адамович", "+375 29 689-25-64", 6 },
                    { 187, "Students PGU", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Баранов", "+375 33 726-38-93", 7 },
                    { 188, "Students PGU", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Воронова", "+375 44 763-51-33", 8 },
                    { 189, "Students PGU", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Голубев", "+375 29 800-64-62", 0 },
                    { 190, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Демидова", "+375 33 837-77-91", 1 },
                    { 191, "Staff PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Ермаков", "+375 44 874-90-31", 2 },
                    { 192, "Staff PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Зуева", "+375 29 911-14-60", 3 },
                    { 193, "Staff PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Зайцев", "+375 33 948-27-89", 4 },
                    { 194, "External", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Ковалёва", "+375 44 985-40-29", 5 },
                    { 195, "External", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Казаков", "+375 29 123-53-58", 6 },
                    { 196, "External", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Кузнецова", "+375 33 160-66-87", 7 },
                    { 197, "External", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Козлов", "+375 44 197-79-27", 8 },
                    { 198, "External", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Маркова", "+375 29 234-92-56", 0 },
                    { 199, "External", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Макаров", "+375 33 271-16-85", 1 },
                    { 200, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Орлова", "+375 44 308-29-25", 2 },
                    { 201, "Students PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Орлов", "+375 29 345-42-54", 3 },
                    { 202, "Students PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Петрова", "+375 33 382-55-83", 4 },
                    { 203, "Students PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Поляков", "+375 44 419-68-23", 5 },
                    { 204, "Students PGU", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Сафонова", "+375 29 456-81-52", 6 },
                    { 205, "Students PGU", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Сидоров", "+375 33 493-94-81", 7 },
                    { 206, "Students PGU", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Соловьёва", "+375 44 530-18-21", 8 },
                    { 207, "Students PGU", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Ульянов", "+375 29 567-31-50", 0 },
                    { 208, "Students PGU", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Фёдорова", "+375 33 604-44-79", 1 },
                    { 209, "Students PGU", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Шевчук", "+375 44 641-57-19", 2 },
                    { 210, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Адамович", "+375 29 678-70-48", 3 },
                    { 211, "Staff PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Баранов", "+375 33 715-83-77", 4 },
                    { 212, "Staff PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Воронова", "+375 44 752-96-17", 5 },
                    { 213, "Staff PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Голубев", "+375 29 789-20-46", 6 },
                    { 214, "External", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Демидова", "+375 33 826-33-75", 7 },
                    { 215, "External", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Ермаков", "+375 44 863-46-15", 8 },
                    { 216, "External", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Зуева", "+375 29 900-59-44", 0 },
                    { 217, "External", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Зайцев", "+375 33 937-72-73", 1 },
                    { 218, "External", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Ковалёва", "+375 44 974-85-13", 2 },
                    { 219, "External", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Климович", "+375 29 112-98-42", 3 },
                    { 220, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Лапицкая", "+375 33 149-22-71", 4 },
                    { 221, "Students PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Кузьмич", "+375 44 186-35-11", 5 },
                    { 222, "Students PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Михайлова", "+375 29 223-48-40", 6 },
                    { 223, "Students PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Макаров", "+375 33 260-61-69", 7 },
                    { 224, "Students PGU", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Орлова", "+375 44 297-74-98", 8 },
                    { 225, "Students PGU", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Орлов", "+375 29 334-87-38", 0 },
                    { 226, "Students PGU", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Петрова", "+375 33 371-11-67", 1 },
                    { 227, "Students PGU", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Поляков", "+375 44 408-24-96", 2 },
                    { 228, "Students PGU", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Сафонова", "+375 29 445-37-36", 3 },
                    { 229, "Students PGU", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Сидоров", "+375 33 482-50-65", 4 },
                    { 230, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Соловьёва", "+375 44 519-63-94", 5 },
                    { 231, "Staff PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Ульянов", "+375 29 556-76-34", 6 },
                    { 232, "Staff PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Фёдорова", "+375 33 593-89-63", 7 },
                    { 233, "Staff PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Шевчук", "+375 44 630-13-92", 8 },
                    { 234, "External", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Адамович", "+375 29 667-26-32", 0 },
                    { 235, "External", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Баранов", "+375 33 704-39-61", 1 },
                    { 236, "External", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Воронова", "+375 44 741-52-90", 2 },
                    { 237, "External", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Голубев", "+375 29 778-65-30", 3 },
                    { 238, "External", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Демидова", "+375 33 815-78-59", 4 },
                    { 239, "External", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Жданов", "+375 44 852-91-88", 5 },
                    { 240, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Калинина", "+375 29 889-15-28", 6 },
                    { 241, "Students PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Иванов", "+375 33 926-28-57", 7 },
                    { 242, "Students PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Козлова", "+375 44 963-41-86", 8 },
                    { 243, "Students PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Климович", "+375 29 101-54-26", 0 },
                    { 244, "Students PGU", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Лапицкая", "+375 33 138-67-55", 1 },
                    { 245, "Students PGU", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Кузьмич", "+375 44 175-80-84", 2 },
                    { 246, "Students PGU", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Михайлова", "+375 29 212-93-24", 3 },
                    { 247, "Students PGU", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Макаров", "+375 33 249-17-53", 4 },
                    { 248, "Students PGU", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Орлова", "+375 44 286-30-82", 5 },
                    { 249, "Students PGU", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Орлов", "+375 29 323-43-22", 6 },
                    { 250, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Петрова", "+375 33 360-56-51", 7 },
                    { 251, "Staff PGU", new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Поляков", "+375 44 397-69-80", 8 },
                    { 252, "Staff PGU", new DateTime(2026, 12, 3, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Сафонова", "+375 29 434-82-20", 0 },
                    { 253, "Staff PGU", new DateTime(2026, 12, 2, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Сидоров", "+375 33 471-95-49", 1 },
                    { 254, "External", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Соловьёва", "+375 44 508-19-78", 2 },
                    { 255, "External", new DateTime(2026, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Ульянов", "+375 29 545-32-18", 3 },
                    { 256, "External", new DateTime(2026, 11, 29, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Фёдорова", "+375 33 582-45-47", 4 },
                    { 257, "External", new DateTime(2026, 11, 28, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Шевчук", "+375 44 619-58-76", 5 },
                    { 258, "External", new DateTime(2026, 11, 27, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Адамович", "+375 29 656-71-16", 6 },
                    { 259, "External", new DateTime(2026, 11, 26, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Василевский", "+375 33 693-84-45", 7 },
                    { 260, "Students PGU", new DateTime(2026, 11, 25, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Гончарова", "+375 44 730-97-74", 8 },
                    { 261, "Students PGU", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), null, "Антон Данилюк", "+375 29 767-21-14", 0 },
                    { 262, "Students PGU", new DateTime(2026, 11, 23, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вера Егорова", "+375 33 804-34-43", 1 },
                    { 263, "Students PGU", new DateTime(2026, 11, 22, 10, 0, 0, 0, DateTimeKind.Utc), null, "Вадим Жданов", "+375 44 841-47-72", 2 },
                    { 264, "Students PGU", new DateTime(2026, 11, 21, 10, 0, 0, 0, DateTimeKind.Utc), null, "Галина Калинина", "+375 29 878-60-12", 3 },
                    { 265, "Students PGU", new DateTime(2026, 11, 20, 10, 0, 0, 0, DateTimeKind.Utc), null, "Глеб Иванов", "+375 33 915-73-41", 4 },
                    { 266, "Students PGU", new DateTime(2026, 11, 19, 10, 0, 0, 0, DateTimeKind.Utc), null, "Евгения Козлова", "+375 44 952-86-70", 5 },
                    { 267, "Students PGU", new DateTime(2026, 11, 18, 10, 0, 0, 0, DateTimeKind.Utc), null, "Денис Климович", "+375 29 989-10-10", 6 },
                    { 268, "Students PGU", new DateTime(2026, 11, 17, 10, 0, 0, 0, DateTimeKind.Utc), null, "Кристина Лапицкая", "+375 33 127-23-39", 7 },
                    { 269, "Students PGU", new DateTime(2026, 11, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, "Иван Кузьмич", "+375 44 164-36-68", 8 },
                    { 270, "Students PGU", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), null, "Лариса Михайлова", "+375 29 201-49-97", 0 },
                    { 271, "Staff PGU", new DateTime(2026, 12, 14, 10, 0, 0, 0, DateTimeKind.Utc), null, "Михаил Макаров", "+375 33 238-62-37", 1 },
                    { 272, "Staff PGU", new DateTime(2026, 12, 13, 10, 0, 0, 0, DateTimeKind.Utc), null, "Мария Орлова", "+375 44 275-75-66", 2 },
                    { 273, "Staff PGU", new DateTime(2026, 12, 12, 10, 0, 0, 0, DateTimeKind.Utc), null, "Олег Орлов", "+375 29 312-88-95", 3 },
                    { 274, "External", new DateTime(2026, 12, 11, 10, 0, 0, 0, DateTimeKind.Utc), null, "Наталья Петрова", "+375 33 349-12-35", 4 },
                    { 275, "External", new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Utc), null, "Роман Поляков", "+375 44 386-25-64", 5 },
                    { 276, "External", new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Utc), null, "Светлана Сафонова", "+375 29 423-38-93", 6 },
                    { 277, "External", new DateTime(2026, 12, 8, 10, 0, 0, 0, DateTimeKind.Utc), null, "Тимур Сидоров", "+375 33 460-51-33", 7 },
                    { 278, "External", new DateTime(2026, 12, 7, 10, 0, 0, 0, DateTimeKind.Utc), null, "Юлия Соловьёва", "+375 44 497-64-62", 8 },
                    { 279, "External", new DateTime(2026, 12, 6, 10, 0, 0, 0, DateTimeKind.Utc), null, "Алексей Филиппов", "+375 29 534-77-91", 0 },
                    { 280, "Students PGU", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), null, "Анна Шевченко", "+375 33 571-90-31", 1 }
                });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 775.00m, "Коммунальные услуги", "Подпитка испарения, промывка фильтров и душевые раздевалок.", new DateTime(2026, 11, 24, 10, 0, 0, 0, DateTimeKind.Utc), "Водоснабжение и водоотведение за месяц (250 м³ × 3.10 BYN)", "КПУП «Пинскводоканал»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 540.00m, "Химия и водоподготовка", "Поддержание нормативного уровня хлора (0.3–0.5 мг/л) и pH (7.2–7.6).", new DateTime(2026, 11, 26, 14, 0, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Реагенты: жидкий гипохлорит натрия («Дельхлор»), коагулянт, pH-", "ЗАО «БелАсептика» / ООО «Акваполис»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amount", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 1428.00m, "Циркуляционные насосы фильтрации, осушители воздуха и освещение зала.", new DateTime(2026, 12, 3, 11, 30, 0, 0, DateTimeKind.Utc), "Электроэнергия за месяц: насосы 24/7, вентиляция (4200 кВт·ч × 0.34 BYN)", "РУП «Брестэнерго» (Пинские электросети)" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 4800.00m, "Зарплаты и ФСЗН", "Первая из 2 выплат в месяц по штатному расписанию бассейна г. Пинск.", new DateTime(2026, 12, 5, 10, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "ФОТ штата бассейна — 1-я выплата за месяц (аванс, 12 ставок)", "Тренеры, кассиры, техник ВКХ, КИПиА, спасатели" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 1450.00m, "Капремонт и ТО", "Этап капитального ремонта чаши малого спортивного бассейна 25 м.", new DateTime(2026, 12, 10, 13, 0, 0, 0, DateTimeKind.Utc), "Малый бассейн (25 м)", "Плановый капремонт малого бассейна (гидроизоляция и плитка)", "ОАО «Стройтрест №2» (г. Пинск)" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Amount", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 290.00m, "Микробиологический и химический анализ проб воды чаши и смывов.", new DateTime(2026, 12, 11, 9, 30, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Лабораторный санитарно-эпидемиологический контроль воды", "ГУ «Пинский зональный ЦГиЭ»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 210.00m, "Прочее", "Санитарная обработка обходных дорожек, душевых и медпункта.", new DateTime(2026, 12, 12, 12, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Хозинвентарь, дезсредства для раздевалок и аптечка медпункта", "РУП «Брестская фармация» / Хозтовары" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 3897.59m, "Коммунальные услуги", "Подогрев воды и отопление зала по тарифу для бюджетных организаций (229.27 BYN/Гкал).", new DateTime(2026, 12, 18, 11, 0, 0, 0, DateTimeKind.Utc), "Теплоснабжение и подогрев воды 27.4°C за месяц (17 Гкал × 229.27 BYN)", "РУП «Брестэнерго»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { "Капремонт и ТО", "Калибровка датчиков КИПиА и чистка пластинчатого теплообменника.", new DateTime(2026, 12, 19, 15, 0, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Текущее ТО автоматики дозирования хлора и теплообменника", "ЧТУП «Праймпул Сервис»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 6200.00m, "Зарплаты и ФСЗН", "Вторая из 2 выплат в месяц: окончательный расчёт и отчисления в ФСЗН.", new DateTime(2026, 12, 20, 12, 0, 0, 0, DateTimeKind.Utc), "ФОТ штата бассейна — 2-я выплата за месяц (расчёт + ФСЗН 34%)", "Штат 12 чел.: администрация, тренеры, служба водоподготовки" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20141,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity" },
                values: new object[] { 408.00m, null, "СДЮШОР г. Пинск (договор аренды)", new DateTime(2026, 11, 23, 11, 0, 0, 0, DateTimeKind.Utc), 6 });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20142,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 408.00m, null, "Касса УСК «Волна» (разовые за 22–29.11)", new DateTime(2026, 11, 25, 19, 0, 0, 0, DateTimeKind.Utc), "Cash", 48, 1, "Большой бассейн (25×50 м) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20143,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 352.00m, null, "Детская группа (абонементы, 1-я нед.)", new DateTime(2026, 11, 27, 15, 0, 0, 0, DateTimeKind.Utc), "Card", 8, 9, "Обучение плаванию (дети) — 4 посещения" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20144,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 136.00m, null, "Касса УСК «Волна» (абонементы 4 пос.)", new DateTime(2026, 11, 28, 18, 0, 0, 0, DateTimeKind.Utc), 4, 2, "Большой бассейн — Абонемент (4 посещения)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20145,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity" },
                values: new object[] { 544.00m, null, "ОАО «Пинскдрев» (сотрудники)", new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), 8 });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20146,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 442.00m, null, "Касса УСК «Волна» (разовые за 30.11–06.12)", new DateTime(2026, 12, 2, 19, 0, 0, 0, DateTimeKind.Utc), 52, 1, "Большой бассейн (25×50 м) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20147,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 256.00m, null, "Взрослая группа обучения (декабрь)", new DateTime(2026, 12, 4, 18, 30, 0, 0, DateTimeKind.Utc), "Card", 4, 12, "Обучение плаванию (взрослые) — 4 посещения" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20148,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 110.00m, null, "Детская группа (разовые занятия)", new DateTime(2026, 12, 5, 16, 0, 0, 0, DateTimeKind.Utc), "Cash", 10, 8, "Обучение плаванию (дети) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20149,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 340.00m, null, "Пинский медколледж (оздоровление)", new DateTime(2026, 12, 7, 15, 0, 0, 0, DateTimeKind.Utc), 10, 2, "Большой бассейн — Абонемент (4 посещения)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20150,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 459.00m, null, "Касса УСК «Волна» (разовые за 07–13.12)", new DateTime(2026, 12, 9, 19, 30, 0, 0, DateTimeKind.Utc), 54, 1, "Большой бассейн (25×50 м) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20151,
                columns: new[] { "Amount", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 352.00m, "Детская группа — абонементы (8 пос.)", new DateTime(2026, 12, 11, 14, 0, 0, 0, DateTimeKind.Utc), 4, 10, "Обучение плаванию (дети) — 8 посещений" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20152,
                columns: new[] { "Amount", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 204.00m, "Касса УСК «Волна» (абонементы 8 пос.)", new DateTime(2026, 12, 13, 18, 0, 0, 0, DateTimeKind.Utc), 3, 3, "Большой бассейн — Абонемент (8 посещений)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20153,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity" },
                values: new object[] { 68.00m, 1, "Максим Савчук", new DateTime(2026, 12, 16, 10, 15, 0, 0, DateTimeKind.Utc), 1 });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20154,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 88.00m, 15, "Матвей Ярошевич", new DateTime(2026, 12, 17, 14, 20, 0, 0, DateTimeKind.Utc), 1, 10, "Обучение плаванию (дети) — 8 посещений" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20155,
                columns: new[] { "Amount", "ClientName", "CreatedAt", "PaymentMethod", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 408.00m, "ОАО «Кузлитмаш» (оздоровление)", new DateTime(2026, 12, 17, 16, 0, 0, 0, DateTimeKind.Utc), "Card", 6, 3, "Большой бассейн — Абонемент (8 посещений)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20156,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "Quantity" },
                values: new object[] { 34.00m, 9, "Артём Громов", new DateTime(2026, 12, 18, 9, 40, 0, 0, DateTimeKind.Utc), "Cash", 1 });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20157,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "Quantity", "ServiceId", "ServiceItem" },
                values: new object[] { 64.00m, 13, "Дмитрий Богданович", new DateTime(2026, 12, 18, 17, 10, 0, 0, DateTimeKind.Utc), 1, 12, "Обучение плаванию (взрослые) — 4 посещения" });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "Quantity", "ServiceId", "ServiceItem", "Status" },
                values: new object[,]
                {
                    { 20158, 68.00m, 2, "Дарья Лебедева", new DateTime(2026, 12, 19, 11, 5, 0, 0, DateTimeKind.Utc), "Card", 1, 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20159, 44.00m, 16, "София Гриневич", new DateTime(2026, 12, 19, 15, 30, 0, 0, DateTimeKind.Utc), "Cash", 1, 9, "Обучение плаванию (дети) — 4 посещения", "Completed" },
                    { 20160, 8.50m, 14, "Татьяна Литвинчук", new DateTime(2026, 12, 20, 12, 45, 0, 0, DateTimeKind.Utc), "Cash", 1, 1, "Большой бассейн (25×50 м) — Разовое", "Completed" },
                    { 20161, 68.00m, 11, "Сергей Мельник", new DateTime(2026, 12, 20, 16, 0, 0, 0, DateTimeKind.Utc), "Card", 1, 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20162, 493.00m, null, "Касса УСК «Волна» (разовые за 14–21.12)", new DateTime(2026, 12, 20, 19, 30, 0, 0, DateTimeKind.Utc), "Cash", 58, 1, "Большой бассейн (25×50 м) — Разовое", "Completed" },
                    { 20163, 68.00m, 5, "Владислав Мороз", new DateTime(2026, 12, 21, 9, 10, 0, 0, DateTimeKind.Utc), "Card", 1, 3, "Большой бассейн — Абонемент (8 посещений)", "Completed" },
                    { 20164, 16.00m, 18, "Вероника Пашкевич", new DateTime(2026, 12, 21, 13, 25, 0, 0, DateTimeKind.Utc), "Cash", 1, 11, "Обучение плаванию (взрослые) — Разовое", "Completed" },
                    { 20165, 136.00m, null, "Касса УСК «Волна» (абонементы 4 пос.)", new DateTime(2026, 12, 21, 17, 15, 0, 0, DateTimeKind.Utc), "Card", 4, 2, "Большой бассейн — Абонемент (4 посещения)", "Completed" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BudgetFundings");

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20158);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20159);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20160);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20161);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20162);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20163);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20164);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20165);

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Transactions");

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 4350.00m, "Зарплаты и ФСЗН", "Оплата труда тренерско-преподавательского состава секций плавания за расчётный период.", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Зарплата тренеров и инструкторов (+ ФСЗН 34%)", "Мельникова О.В., Скорина А.А., Беленко В.Н." });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 5400.00m, "Зарплаты и ФСЗН", "Фонд оплаты труда административного, медицинского и инженерно-технического персонала.", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Зарплата техслужбы водоподготовки, КИПиА и кассы (+ ФСЗН)", "Администратор, кассиры, техник ВКХ, инженер КИПиА" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amount", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 4820.00m, "Подогрев 2750 м³ воды в чаше 50×25 м и отопление зала по тарифу для бюджетных организаций.", new DateTime(2026, 12, 16, 11, 0, 0, 0, DateTimeKind.Utc), "Теплоснабжение и подогрев воды 27.4°C (229.27 BYN/Гкал)", "РУП «Брестэнерго»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 2150.00m, "Коммунальные услуги", "Круглосуточная циркуляция воды через песчано-гравийные фильтры, осушители воздуха и освещение.", new DateTime(2026, 12, 17, 11, 30, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Электроэнергия: насосы фильтрации 24/7, вентиляция и свет", "РУП «Брестэнерго» (Пинские электросети)" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 1180.00m, "Коммунальные услуги", "Компенсация испарения, обратная промывка фильтров водоподготовки и душевые раздевалок.", new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Водоснабжение и водоотведение (подпитка и промывка фильтров)", "КПУП «Пинскводоканал»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Amount", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 1240.00m, "Обеззараживание и поддержание нормативного уровня свободного хлора (0.3–0.5 мг/л) и pH (7.2–7.6).", new DateTime(2026, 12, 18, 14, 0, 0, 0, DateTimeKind.Utc), "Большой бассейн (50 м)", "Реагенты: жидкий гипохлорит натрия («Дельхлор»), коагулянт, pH-", "ЗАО «БелАсептика» / ООО «Акваполис»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { 3900.00m, "Капремонт и ТО", "Этап капитального ремонта чаши малого спортивного бассейна 25 м и переливных лотков.", new DateTime(2026, 12, 19, 13, 0, 0, 0, DateTimeKind.Utc), "Малый бассейн (25 м)", "Плановый капремонт малого бассейна (гидроизоляция и плитка)", "ОАО «Стройтрест №2» (г. Пинск)" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 780.00m, "Капремонт и ТО", "Калибровка электродов КИПиА, чистка пластинчатого теплообменника и проверка задвижек.", new DateTime(2026, 12, 20, 11, 0, 0, 0, DateTimeKind.Utc), "Текущее ТО автоматики дозирования хлора и теплообменника", "ЧТУП «Праймпул Сервис»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Category", "Description", "ExpenseDate", "PoolZone", "Title", "Vendor" },
                values: new object[] { "Химия и водоподготовка", "Микробиологический и химический анализ проб воды чаши и смывов с поверхностей.", new DateTime(2026, 12, 21, 9, 30, 0, 0, DateTimeKind.Utc), "Весь комплекс УСК «Волна»", "Лабораторный санитарно-эпидемиологический контроль воды", "ГУ «Пинский зональный ЦГиЭ»" });

            migrationBuilder.UpdateData(
                table: "Expenses",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Amount", "Category", "Description", "ExpenseDate", "Title", "Vendor" },
                values: new object[] { 420.00m, "Прочее", "Расходные материалы для санитарной обработки обходных дорожек, душевых и медпункта.", new DateTime(2026, 12, 21, 12, 0, 0, 0, DateTimeKind.Utc), "Хозинвентарь, дезсредства для раздевалок и аптечка медпункта", "РУП «Брестская фармация» / Хозтовары" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20141,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt" },
                values: new object[] { 68.00m, 1, "Максим Савчук", new DateTime(2026, 12, 16, 10, 15, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20142,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem" },
                values: new object[] { 88.00m, 15, "Матвей Ярошевич", new DateTime(2026, 12, 17, 14, 20, 0, 0, DateTimeKind.Utc), "Card", 10, "Обучение плаванию (дети) — 8 посещений" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20143,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem" },
                values: new object[] { 34.00m, 9, "Артём Громов", new DateTime(2026, 12, 18, 9, 40, 0, 0, DateTimeKind.Utc), "Cash", 2, "Большой бассейн — Абонемент (4 посещения)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20144,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 64.00m, 13, "Дмитрий Богданович", new DateTime(2026, 12, 18, 17, 10, 0, 0, DateTimeKind.Utc), 12, "Обучение плаванию (взрослые) — 4 посещения" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20145,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt" },
                values: new object[] { 68.00m, 2, "Дарья Лебедева", new DateTime(2026, 12, 19, 11, 5, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20146,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 44.00m, 16, "София Гриневич", new DateTime(2026, 12, 19, 15, 30, 0, 0, DateTimeKind.Utc), 9, "Обучение плаванию (дети) — 4 посещения" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20147,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem" },
                values: new object[] { 8.50m, 14, "Татьяна Литвинчук", new DateTime(2026, 12, 20, 12, 45, 0, 0, DateTimeKind.Utc), "Cash", 1, "Большой бассейн (25×50 м) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20148,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem" },
                values: new object[] { 68.00m, 11, "Сергей Мельник", new DateTime(2026, 12, 20, 16, 0, 0, 0, DateTimeKind.Utc), "Card", 3, "Большой бассейн — Абонемент (8 посещений)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20149,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 68.00m, 5, "Владислав Мороз", new DateTime(2026, 12, 21, 9, 10, 0, 0, DateTimeKind.Utc), 3, "Большой бассейн — Абонемент (8 посещений)" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20150,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 16.00m, 18, "Вероника Пашкевич", new DateTime(2026, 12, 21, 13, 25, 0, 0, DateTimeKind.Utc), 11, "Обучение плаванию (взрослые) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20151,
                columns: new[] { "Amount", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 4200.00m, "СДЮШОР г. Пинск (договор аренды)", new DateTime(2026, 12, 15, 11, 0, 0, 0, DateTimeKind.Utc), null, "Аренда дорожек организациями" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20152,
                columns: new[] { "Amount", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 5800.00m, "ПолесГУ (учебные часы и секции)", new DateTime(2026, 12, 16, 14, 0, 0, 0, DateTimeKind.Utc), null, "Студенческие секции и учебные часы" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20153,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt" },
                values: new object[] { 2720.00m, null, "ОАО «Пинскдрев» (корпоратив)", new DateTime(2026, 12, 17, 12, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20154,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 1850.00m, null, "ГУО «Гимназия №2 г. Пинска»", new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Utc), 9, "Обучение плаванию (дети) — 4 посещения" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20155,
                columns: new[] { "Amount", "ClientName", "CreatedAt", "PaymentMethod", "ServiceId", "ServiceItem" },
                values: new object[] { 3950.00m, "Касса УСК «Волна» (сводная за субботу)", new DateTime(2026, 12, 19, 19, 30, 0, 0, DateTimeKind.Utc), "Cash", 1, "Большой бассейн (25×50 м) — Разовое" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20156,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "PaymentMethod" },
                values: new object[] { 3400.00m, null, "Касса УСК «Волна» (сводная за воскресенье)", new DateTime(2026, 12, 20, 19, 30, 0, 0, DateTimeKind.Utc), "Card" });

            migrationBuilder.UpdateData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: 20157,
                columns: new[] { "Amount", "ClientId", "ClientName", "CreatedAt", "ServiceId", "ServiceItem" },
                values: new object[] { 3300.00m, null, "ОАО «Кузлитмаш» (оздоровление)", new DateTime(2026, 12, 21, 14, 15, 0, 0, DateTimeKind.Utc), 3, "Большой бассейн — Абонемент (8 посещений)" });
        }
    }
}
