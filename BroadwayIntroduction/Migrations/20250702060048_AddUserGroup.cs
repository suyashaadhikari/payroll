using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class AddUserGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AllowanceHead",
                table: "AllowanceHead");

            migrationBuilder.RenameTable(
                name: "AllowanceHead",
                newName: "AllowanceHeads");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AllowanceHeads",
                table: "AllowanceHeads",
                column: "AllowanceHeadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AllowanceHeads",
                table: "AllowanceHeads");

            migrationBuilder.RenameTable(
                name: "AllowanceHeads",
                newName: "AllowanceHead");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AllowanceHead",
                table: "AllowanceHead",
                column: "AllowanceHeadId");
        }
    }
}
