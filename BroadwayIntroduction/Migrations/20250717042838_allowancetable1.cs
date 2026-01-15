using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class allowancetable1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AllowanceHeads",
                table: "AllowanceHeads");

            migrationBuilder.RenameTable(
                name: "AllowanceHeads",
                newName: "Allowance");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Allowance",
                table: "Allowance",
                column: "AllowanceHeadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Allowance",
                table: "Allowance");

            migrationBuilder.RenameTable(
                name: "Allowance",
                newName: "AllowanceHeads");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AllowanceHeads",
                table: "AllowanceHeads",
                column: "AllowanceHeadId");
        }
    }
}
