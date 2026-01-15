using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class allowancetable12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AllowanceHeadName",
                table: "Allowance",
                newName: "AllowanceName");

            migrationBuilder.RenameColumn(
                name: "AllowanceHeadCode",
                table: "Allowance",
                newName: "AllowanceCode");

            migrationBuilder.RenameColumn(
                name: "AllowanceHeadId",
                table: "Allowance",
                newName: "AllowanceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AllowanceName",
                table: "Allowance",
                newName: "AllowanceHeadName");

            migrationBuilder.RenameColumn(
                name: "AllowanceCode",
                table: "Allowance",
                newName: "AllowanceHeadCode");

            migrationBuilder.RenameColumn(
                name: "AllowanceId",
                table: "Allowance",
                newName: "AllowanceHeadId");
        }
    }
}
