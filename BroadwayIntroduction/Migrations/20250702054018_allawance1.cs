using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class allawance1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AllowanceHead",
                columns: table => new
                {
                    AllowanceHeadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AllowanceHeadName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AllowanceHeadCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderKey = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AllowanceHead", x => x.AllowanceHeadId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AllowanceHead");
        }
    }
}
