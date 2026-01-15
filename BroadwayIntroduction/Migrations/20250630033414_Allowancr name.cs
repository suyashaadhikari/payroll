using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class Allowancrname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DeductionHeadId",
                table: "EmployeeAllowanceInfo",
                newName: "AllowanceHeadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AllowanceHeadId",
                table: "EmployeeAllowanceInfo",
                newName: "DeductionHeadId");
        }
    }
}
