using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GolfFinder.Api.Migrations
{
    /// <inheritdoc />
    public partial class StoreRegionAsText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Region",
                table: "GolfCourses",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Region",
                value: "North");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Region",
                value: "North");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Region",
                value: "East");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 4,
                column: "Region",
                value: "West");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Region",
                value: "South");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 6,
                column: "Region",
                value: "West");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 7,
                column: "Region",
                value: "South");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Region",
                table: "GolfCourses",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Region",
                value: 0);

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Region",
                value: 0);

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Region",
                value: 2);

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 4,
                column: "Region",
                value: 3);

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Region",
                value: 1);

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 6,
                column: "Region",
                value: 3);

            migrationBuilder.UpdateData(
                table: "GolfCourses",
                keyColumn: "Id",
                keyValue: 7,
                column: "Region",
                value: 1);
        }
    }
}
