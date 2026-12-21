using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoolFinance.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePolessuPoolsAndLanes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Instructor",
                table: "PoolSessions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PoolType",
                table: "PoolSessions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Activity", "Instructor", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "StudentSection", "Мельникова О.В.", 10, 8, "BigPool", "09:15 - 10:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Instructor", "LaneNumber", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { null, 2, 4, "BigPool", "09:15 - 10:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Activity", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot", "Trainer" },
                values: new object[] { "FreeSwim", null, 3, 8, 3, "BigPool", "09:15 - 10:00", null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Activity", "Instructor", "LaneNumber", "Occupancy", "PoolType", "TimeSlot", "Trainer" },
                values: new object[] { "FreeSwim", null, 4, 5, "BigPool", "13:00 - 13:45", null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Activity", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "KidsSwimming", "Скорина А.А.", 5, 10, 9, "BigPool", "15:30 - 16:15" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Instructor", "LaneNumber", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { null, 6, 6, "BigPool", "16:45 - 17:30" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Instructor", "LaneNumber", "PoolType", "TimeSlot" },
                values: new object[] { null, 7, "BigPool", "18:00 - 18:45" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Instructor", "LaneNumber", "PoolType", "TimeSlot", "Trainer" },
                values: new object[] { "Аренда: СДЮШОР г. Пинск", 8, "BigPool", "18:00 - 18:45", null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Activity", "Instructor", "LaneNumber", "Occupancy", "PoolType", "TimeSlot", "Trainer" },
                values: new object[] { "FreeSwim", null, 9, 4, "BigPool", "19:15 - 20:00", null });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Activity", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "StudentSection", "Беленко В.Н.", 10, 10, 10, "BigPool", "18:00 - 18:45" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Activity", "DayOfWeek", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "KidsSwimming", "Tuesday", "Мельникова О.В.", 1, 10, 8, "BigPool", "16:45 - 17:30" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "DayOfWeek", "Instructor", "LaneNumber", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "Tuesday", null, 2, 3, "BigPool", "09:15 - 10:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "DayOfWeek", "Instructor", "LaneNumber", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "Tuesday", null, 5, 5, "BigPool", "13:00 - 13:45" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Activity", "DayOfWeek", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "KidsSwimming", "Tuesday", "Мельникова О.В.", 1, 10, 10, "BigPool", "18:00 - 18:45" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Activity", "DayOfWeek", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot" },
                values: new object[] { "AdultsSwimming", "Tuesday", "Мельникова О.В.", 10, 8, 6, "BigPool", "19:15 - 20:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Activity", "DayOfWeek", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot", "Trainer" },
                values: new object[] { "FreeSwim", "Wednesday", null, 3, 8, 4, "BigPool", "09:15 - 10:00", null });

            migrationBuilder.InsertData(
                table: "PoolSessions",
                columns: new[] { "Id", "Activity", "DayOfWeek", "Instructor", "LaneNumber", "MaxCapacity", "Occupancy", "PoolType", "TimeSlot", "Trainer" },
                values: new object[,]
                {
                    { 17, "StudentSection", "Wednesday", "Скорина А.А.", 4, 10, 7, "BigPool", "15:30 - 16:15", null },
                    { 18, "FreeSwim", "Wednesday", null, 6, 8, 6, "BigPool", "18:00 - 18:45", null },
                    { 19, "KidsSwimming", "Thursday", "Мельникова О.В.", 1, 10, 9, "BigPool", "16:45 - 17:30", null },
                    { 20, "AdultsSwimming", "Thursday", "Мельникова О.В.", 10, 8, 5, "BigPool", "19:15 - 20:00", null },
                    { 21, "FreeSwim", "Thursday", null, 4, 8, 4, "BigPool", "18:00 - 18:45", null },
                    { 22, "FreeSwim", "Friday", null, 2, 8, 5, "BigPool", "13:00 - 13:45", null },
                    { 23, "FreeSwim", "Friday", null, 5, 8, 7, "BigPool", "18:00 - 18:45", null },
                    { 24, "PrivateHire", "Friday", "Аренда: ОАО Пинскдрев", 9, 1, 1, "BigPool", "16:45 - 17:30", null },
                    { 25, "KidsSwimming", "Saturday", "Беленко В.Н.", 1, 10, 8, "BigPool", "09:15 - 10:00", null },
                    { 26, "FreeSwim", "Saturday", null, 3, 8, 6, "BigPool", "09:15 - 10:00", null },
                    { 27, "FreeSwim", "Saturday", null, 5, 8, 5, "BigPool", "15:30 - 16:15", null },
                    { 28, "AdultsSwimming", "Saturday", "Мельникова О.В.", 10, 8, 6, "BigPool", "18:00 - 18:45", null },
                    { 29, "FreeSwim", "Sunday", null, 4, 8, 4, "BigPool", "09:15 - 10:00", null },
                    { 30, "FreeSwim", "Sunday", null, 6, 8, 6, "BigPool", "13:00 - 13:45", null },
                    { 31, "KidsSwimming", "Monday", "Мельникова О.В.", 1, 8, 0, "SmallPool", "16:45 - 17:30", null },
                    { 32, "ParentChild", "Monday", "Совместный сеанс (3+ лет)", 2, 6, 0, "SmallPool", "18:00 - 18:45", null },
                    { 33, "ParentChild", "Saturday", "Совместный сеанс (3+ лет)", 3, 6, 0, "SmallPool", "13:00 - 13:45", null },
                    { 34, "AdultsSwimming", "Tuesday", "Скорина А.А.", 4, 8, 0, "SmallPool", "18:00 - 18:45", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DropColumn(
                name: "Instructor",
                table: "PoolSessions");

            migrationBuilder.DropColumn(
                name: "PoolType",
                table: "PoolSessions");

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Activity", "MaxCapacity", "Occupancy", "TimeSlot" },
                values: new object[] { "FreeSwim", 8, 4, "08:00 - 09:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "LaneNumber", "Occupancy", "TimeSlot" },
                values: new object[] { 1, 6, "09:00 - 10:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Activity", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot", "Trainer" },
                values: new object[] { "AquaAerobics", 1, 12, 12, "10:00 - 11:00", "Елена Смирнова" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Activity", "LaneNumber", "Occupancy", "TimeSlot", "Trainer" },
                values: new object[] { "SportsClub", 1, 8, "17:00 - 18:00", "Дмитрий Волков" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Activity", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot" },
                values: new object[] { "FreeSwim", 2, 8, 3, "08:00 - 09:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "LaneNumber", "Occupancy", "TimeSlot" },
                values: new object[] { 2, 5, "09:00 - 10:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "LaneNumber", "TimeSlot" },
                values: new object[] { 2, "10:00 - 11:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "LaneNumber", "TimeSlot", "Trainer" },
                values: new object[] { 2, "11:00 - 12:00", "Аренда: ООО Газ" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Activity", "LaneNumber", "Occupancy", "TimeSlot", "Trainer" },
                values: new object[] { "SportsClub", 2, 8, "17:00 - 18:00", "Дмитрий Волков" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Activity", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot" },
                values: new object[] { "FreeSwim", 3, 8, 2, "08:00 - 09:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Activity", "DayOfWeek", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot" },
                values: new object[] { "FreeSwim", "Monday", 3, 8, 4, "10:00 - 11:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "DayOfWeek", "LaneNumber", "Occupancy", "TimeSlot" },
                values: new object[] { "Monday", 3, 5, "11:00 - 12:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "DayOfWeek", "LaneNumber", "Occupancy", "TimeSlot" },
                values: new object[] { "Monday", 3, 6, "17:00 - 18:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Activity", "DayOfWeek", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot" },
                values: new object[] { "FreeSwim", "Monday", 4, 8, 4, "09:00 - 10:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Activity", "DayOfWeek", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot" },
                values: new object[] { "PrivateHire", "Monday", 4, 1, 1, "10:00 - 11:00" });

            migrationBuilder.UpdateData(
                table: "PoolSessions",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Activity", "DayOfWeek", "LaneNumber", "MaxCapacity", "Occupancy", "TimeSlot", "Trainer" },
                values: new object[] { "AquaAerobics", "Monday", 4, 12, 10, "17:00 - 18:00", "Елена Смирнова" });
        }
    }
}
