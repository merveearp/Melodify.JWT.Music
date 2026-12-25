using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Melodify.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddUserUsage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserUsages",
                columns: table => new
                {
                    UserUsageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ListeningMonthStartUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MonthlyListeningCount = table.Column<int>(type: "int", nullable: false),
                    SkipHourStartUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HourlySkipCount = table.Column<int>(type: "int", nullable: false),
                    ListeningsSinceLastAd = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserUsages", x => x.UserUsageId);
                    table.ForeignKey(
                        name: "FK_UserUsages_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserUsages_UserId",
                table: "UserUsages",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserUsages");
        }
    }
}
