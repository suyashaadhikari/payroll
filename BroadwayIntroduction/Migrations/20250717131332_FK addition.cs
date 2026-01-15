using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class FKaddition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "CreatedBy",
            //    table: "UserGroup",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "Allowance",
            //    columns: table => new
            //    {
            //        AllowanceId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        AllowanceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        AllowanceCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        OrderKey = table.Column<int>(type: "int", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Allowance", x => x.AllowanceId);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Employee",
            //    columns: table => new
            //    {
            //        EmployeeId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Fullname = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        ContactNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        BasicSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Employee", x => x.EmployeeId);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_EmployeeAllowanceInfo_AllowanceHeadId",
            //    table: "EmployeeAllowanceInfo",
            //    column: "AllowanceHeadId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_EmployeeAllowanceInfo_EmployeeID",
            //    table: "EmployeeAllowanceInfo",
            //    column: "EmployeeID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAllowanceInfo_Allowance_AllowanceHeadId",
                table: "EmployeeAllowanceInfo",
                column: "AllowanceHeadId",
                principalTable: "Allowance",
                principalColumn: "AllowanceId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeAllowanceInfo_Employee_EmployeeID",
                table: "EmployeeAllowanceInfo",
                column: "EmployeeID",
                principalTable: "Employee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAllowanceInfo_Allowance_AllowanceHeadId",
                table: "EmployeeAllowanceInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeAllowanceInfo_Employee_EmployeeID",
                table: "EmployeeAllowanceInfo");

            //migrationBuilder.DropTable(
            //    name: "Allowance");

            //migrationBuilder.DropTable(
            //    name: "Employee");

            //migrationBuilder.DropIndex(
            //    name: "IX_EmployeeAllowanceInfo_AllowanceHeadId",
            //    table: "EmployeeAllowanceInfo");

            //migrationBuilder.DropIndex(
            //    name: "IX_EmployeeAllowanceInfo_EmployeeID",
            //    table: "EmployeeAllowanceInfo");

            //migrationBuilder.DropColumn(
            //    name: "CreatedBy",
            //    table: "UserGroup");
        }
    }
}
