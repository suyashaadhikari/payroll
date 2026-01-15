using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BroadwayIntroduction.Migrations
{
    /// <inheritdoc />
    public partial class text22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmployeeID",
                table: "EmployeeDeductionInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDeductionInfo_DeductionHeadId",
                table: "EmployeeDeductionInfo",
                column: "DeductionHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDeductionInfo_EmployeeID",
                table: "EmployeeDeductionInfo",
                column: "EmployeeID");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeDeductionInfo_DeductionHead_DeductionHeadId",
                table: "EmployeeDeductionInfo",
                column: "DeductionHeadId",
                principalTable: "DeductionHead",
                principalColumn: "DeductionHeadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeDeductionInfo_Employee_EmployeeID",
                table: "EmployeeDeductionInfo",
                column: "EmployeeID",
                principalTable: "Employee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeDeductionInfo_DeductionHead_DeductionHeadId",
                table: "EmployeeDeductionInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeDeductionInfo_Employee_EmployeeID",
                table: "EmployeeDeductionInfo");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDeductionInfo_DeductionHeadId",
                table: "EmployeeDeductionInfo");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDeductionInfo_EmployeeID",
                table: "EmployeeDeductionInfo");

            migrationBuilder.DropColumn(
                name: "EmployeeID",
                table: "EmployeeDeductionInfo");
        }
    }
}
