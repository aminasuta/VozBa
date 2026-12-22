using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Market.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAppSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CheckInOpensHoursBeforeDeparture = table.Column<int>(type: "int", nullable: false),
                    CheckInClosesHoursBeforeDeparture = table.Column<int>(type: "int", nullable: false),
                    CancellationDeadlineHours = table.Column<int>(type: "int", nullable: false),
                    RefundPercentage = table.Column<int>(type: "int", nullable: false),
                    MaxTicketsPerPurchase = table.Column<int>(type: "int", nullable: false),
                    DefaultCurrencyId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppSettings_Currencies_DefaultCurrencyId",
                        column: x => x.DefaultCurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AppSettings",
                columns: new[] { "Id", "CancellationDeadlineHours", "CheckInClosesHoursBeforeDeparture", "CheckInOpensHoursBeforeDeparture", "CreatedAtUtc", "DefaultCurrencyId", "IsDeleted", "MaxTicketsPerPurchase", "ModifiedAtUtc", "RefundPercentage" },
                values: new object[] { 1, 12, 1, 24, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, false, 5, null, 80 });

            migrationBuilder.CreateIndex(
                name: "IX_AppSettings_DefaultCurrencyId",
                table: "AppSettings",
                column: "DefaultCurrencyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppSettings");
        }
    }
}
