using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class AlterTableEmpFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_EmpDepId",
                table: "Employees");

            migrationBuilder.AlterColumn<int>(
                name: "EmpDepId",
                table: "Employees",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_EmpDepId",
                table: "Employees",
                column: "EmpDepId",
                principalTable: "Departments",
                principalColumn: "DepId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Departments_EmpDepId",
                table: "Employees");

            migrationBuilder.AlterColumn<int>(
                name: "EmpDepId",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Departments_EmpDepId",
                table: "Employees",
                column: "EmpDepId",
                principalTable: "Departments",
                principalColumn: "DepId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
