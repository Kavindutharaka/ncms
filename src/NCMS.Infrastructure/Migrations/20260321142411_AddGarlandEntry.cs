using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGarlandEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GarlandEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GirlId = table.Column<int>(type: "int", nullable: false),
                    GirlName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CommissionPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    CommissionEarned = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedById = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GarlandEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GarlandEntries_Girls_GirlId",
                        column: x => x.GirlId,
                        principalTable: "Girls",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GarlandEntries_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GarlandEntries_Users_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_GarlandEntries_CreatedAt",
                table: "GarlandEntries",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GarlandEntries_CreatedById",
                table: "GarlandEntries",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_GarlandEntries_GirlId",
                table: "GarlandEntries",
                column: "GirlId");

            migrationBuilder.CreateIndex(
                name: "IX_GarlandEntries_ProductId",
                table: "GarlandEntries",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GarlandEntries");
        }
    }
}
