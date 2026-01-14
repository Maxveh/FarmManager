using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmManager.Migrations
{
    /// <inheritdoc />
    public partial class contryy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdditionalTerms",
                table: "EmploymentOffers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AdminSignature",
                table: "EmploymentOffers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AdminSignedDate",
                table: "EmploymentOffers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeName",
                table: "EmploymentOffers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeSignature",
                table: "EmploymentOffers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmployeeSignedDate",
                table: "EmploymentOffers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdminSigned",
                table: "EmploymentOffers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsReadyForEmployeeSignature",
                table: "EmploymentOffers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Position",
                table: "EmploymentOffers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Salary",
                table: "EmploymentOffers",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "EmploymentOffers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalTerms",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "AdminSignature",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "AdminSignedDate",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "EmployeeName",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "EmployeeSignature",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "EmployeeSignedDate",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "IsAdminSigned",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "IsReadyForEmployeeSignature",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "Position",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "Salary",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "EmploymentOffers");
        }
    }
}
