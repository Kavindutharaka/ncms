using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NCMS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGirlBillPackageSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "GirlBillItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsPackageHeader",
                table: "GirlBillItems",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "GirlBillItems",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPackageHeader",
                table: "GirlBillItems");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "GirlBillItems");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "GirlBillItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
