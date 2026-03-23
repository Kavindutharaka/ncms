using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGarlandCommissionPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GarlandCommissionPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GirlId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    PaidById = table.Column<int>(type: "int", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarlandCommissionPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GarlandCommissionPayments_Girls_GirlId",
                        column: x => x.GirlId,
                        principalTable: "Girls",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GarlandCommissionPayments_Users_PaidById",
                        column: x => x.PaidById,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GarlandCommissionPayments_GirlId",
                table: "GarlandCommissionPayments",
                column: "GirlId");

            migrationBuilder.CreateIndex(
                name: "IX_GarlandCommissionPayments_PaidById",
                table: "GarlandCommissionPayments",
                column: "PaidById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GarlandCommissionPayments");
        }
    }
}
