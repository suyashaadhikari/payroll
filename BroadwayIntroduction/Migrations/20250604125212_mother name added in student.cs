using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class mothernameaddedinstudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "Student",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "Student");
        }
    }
}
