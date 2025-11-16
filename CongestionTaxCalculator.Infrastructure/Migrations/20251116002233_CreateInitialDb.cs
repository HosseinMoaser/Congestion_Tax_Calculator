using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CongestionTaxCalculator.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateInitialDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DailyCap = table.Column<int>(type: "INTEGER", nullable: false),
                    SingleChargeWindowMinutes = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TollFreeDates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CityId = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TollFreeDates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TollFreeDates_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TollFreeVehicleTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CityId = table.Column<int>(type: "INTEGER", nullable: false),
                    VehicleType = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TollFreeVehicleTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TollFreeVehicleTypes_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TollIntervals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CityId = table.Column<int>(type: "INTEGER", nullable: false),
                    FromTime = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    ToTime = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    Fee = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TollIntervals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TollIntervals_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "DailyCap", "Name", "SingleChargeWindowMinutes" },
                values: new object[] { 1, 60, "Gothenburg", 60 });

            migrationBuilder.InsertData(
                table: "TollFreeDates",
                columns: new[] { "Id", "CityId", "Date" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2013, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 1, new DateTime(2013, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 1, new DateTime(2013, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 1, new DateTime(2013, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, 1, new DateTime(2013, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, 1, new DateTime(2013, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, 1, new DateTime(2013, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, 1, new DateTime(2013, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, 1, new DateTime(2013, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, 1, new DateTime(2013, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, 1, new DateTime(2013, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, 1, new DateTime(2013, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, 1, new DateTime(2013, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, 1, new DateTime(2013, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, 1, new DateTime(2013, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, 1, new DateTime(2013, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "TollFreeVehicleTypes",
                columns: new[] { "Id", "CityId", "VehicleType" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 1, 4 },
                    { 5, 1, 5 },
                    { 6, 1, 6 }
                });

            migrationBuilder.InsertData(
                table: "TollIntervals",
                columns: new[] { "Id", "CityId", "Fee", "FromTime", "ToTime" },
                values: new object[,]
                {
                    { 1, 1, 8, new TimeSpan(0, 6, 0, 0, 0), new TimeSpan(0, 6, 29, 0, 0) },
                    { 2, 1, 13, new TimeSpan(0, 6, 30, 0, 0), new TimeSpan(0, 6, 59, 0, 0) },
                    { 3, 1, 18, new TimeSpan(0, 7, 0, 0, 0), new TimeSpan(0, 7, 59, 0, 0) },
                    { 4, 1, 13, new TimeSpan(0, 8, 0, 0, 0), new TimeSpan(0, 8, 29, 0, 0) },
                    { 5, 1, 8, new TimeSpan(0, 8, 30, 0, 0), new TimeSpan(0, 14, 59, 0, 0) },
                    { 6, 1, 13, new TimeSpan(0, 15, 0, 0, 0), new TimeSpan(0, 15, 29, 0, 0) },
                    { 7, 1, 18, new TimeSpan(0, 15, 30, 0, 0), new TimeSpan(0, 16, 59, 0, 0) },
                    { 8, 1, 13, new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 17, 59, 0, 0) },
                    { 9, 1, 8, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 18, 29, 0, 0) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TollFreeDates_CityId",
                table: "TollFreeDates",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_TollFreeVehicleTypes_CityId",
                table: "TollFreeVehicleTypes",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_TollIntervals_CityId",
                table: "TollIntervals",
                column: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TollFreeDates");

            migrationBuilder.DropTable(
                name: "TollFreeVehicleTypes");

            migrationBuilder.DropTable(
                name: "TollIntervals");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
