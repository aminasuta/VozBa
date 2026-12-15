using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Stations",
                columns: new[] { "Id", "City", "CreatedAtUtc", "IsDeleted", "Latitude", "Longitude", "ModifiedAtUtc", "Name" },
                values: new object[,]
                {
                    { 1, "Sarajevo", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 43.860600m, 18.398500m, null, "Sarajevo" },
                    { 2, "Visoko", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 43.988600m, 18.178500m, null, "Visoko" },
                    { 3, "Kakanj", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 44.129000m, 18.122800m, null, "Kakanj" },
                    { 4, "Zenica", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 44.201900m, 17.908700m, null, "Zenica" },
                    { 5, "Zavidovići", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 44.445800m, 18.150000m, null, "Zavidovići" },
                    { 6, "Maglaj", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 44.546500m, 18.101800m, null, "Maglaj" },
                    { 7, "Doboj", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 44.731200m, 18.085800m, null, "Doboj" },
                    { 8, "Konjic", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 43.652400m, 17.961600m, null, "Konjic" },
                    { 9, "Jablanica", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 43.660000m, 17.761000m, null, "Jablanica" },
                    { 10, "Mostar", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 43.343600m, 17.812400m, null, "Mostar" },
                    { 11, "Čapljina", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), false, 43.120900m, 17.684700m, null, "Čapljina" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Stations_Name",
                table: "Stations",
                column: "Name",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stations");
        }
    }
}
