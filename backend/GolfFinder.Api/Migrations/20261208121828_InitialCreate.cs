using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GolfFinder.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GolfCourses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Par = table.Column<int>(type: "integer", nullable: false),
                    Holes = table.Column<int>(type: "integer", nullable: false),
                    Region = table.Column<string>(type: "text", nullable: false),
                    City = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    Rating = table.Column<double>(type: "double precision", nullable: false),
                    Lat = table.Column<double>(type: "double precision", nullable: false),
                    Lng = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GolfCourses", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "GolfCourses",
                columns: new[] { "Id", "Address", "City", "Holes", "Lat", "Lng", "Name", "Par", "Rating", "Region" },
                values: new object[,]
                {
                    { 1, "12 Lakeview Road", "Northfield", 18, 44.977800000000002, -93.265000000000001, "Lakeview Golf Club", 72, 4.5999999999999996, "North" },
                    { 2, "5 Hill Crest Lane", "Hillside", 9, 45.0105, -93.455500000000001, "Green Hills Course", 36, 4.0999999999999996, "North" },
                    { 3, "88 Sunrise Avenue", "Eastport", 18, 40.712800000000001, -73.935199999999995, "Sunrise Links", 71, 4.4000000000000004, "East" },
                    { 4, "3 Oak Street", "Westbrook", 18, 37.774900000000002, -122.4194, "Old Oak Golf Club", 70, 4.2000000000000002, "West" },
                    { 5, "1 Dune Drive", "Southbay", 18, 25.761700000000001, -80.191800000000001, "Coastal Dunes Course", 72, 4.7999999999999998, "South" },
                    { 6, "47 Maple Way", "Westbrook", 9, 37.804400000000001, -122.27119999999999, "Maple Ridge Golf Club", 35, 3.8999999999999999, "West" },
                    { 7, "3725 PGA Pkwy", "Palm Beach", 18, 26.808460400000001, -82.643912799999995, "Palm Aire Country Club", 72, 4.0, "South" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GolfCourses");
        }
    }
}
