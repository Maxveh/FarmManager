using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmManager.Migrations
{
    /// <inheritdoc />
    public partial class othertbllles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicationEmployeeId",
                table: "EmploymentOffers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApplicationEmployeeId",
                table: "Certificates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "ApplicationEmployees",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "SignedContractPath",
                table: "ApplicationEmployees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmploymentOffers_ApplicationEmployeeId",
                table: "EmploymentOffers",
                column: "ApplicationEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_ApplicationEmployeeId",
                table: "Certificates",
                column: "ApplicationEmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_ApplicationEmployees_ApplicationEmployeeId",
                table: "Certificates",
                column: "ApplicationEmployeeId",
                principalTable: "ApplicationEmployees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmploymentOffers_ApplicationEmployees_ApplicationEmployeeId",
                table: "EmploymentOffers",
                column: "ApplicationEmployeeId",
                principalTable: "ApplicationEmployees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_ApplicationEmployees_ApplicationEmployeeId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_EmploymentOffers_ApplicationEmployees_ApplicationEmployeeId",
                table: "EmploymentOffers");

            migrationBuilder.DropIndex(
                name: "IX_EmploymentOffers_ApplicationEmployeeId",
                table: "EmploymentOffers");

            migrationBuilder.DropIndex(
                name: "IX_Certificates_ApplicationEmployeeId",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "ApplicationEmployeeId",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "ApplicationEmployeeId",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "ApplicationEmployees");

            migrationBuilder.DropColumn(
                name: "SignedContractPath",
                table: "ApplicationEmployees");
        }
    }
}
