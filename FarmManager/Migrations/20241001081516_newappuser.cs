using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmManager.Migrations
{
    /// <inheritdoc />
    public partial class newappuser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "TaskSubmissions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "EmploymentOffers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContractSignedDate",
                table: "EmploymentOffers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Certificates",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SignedContractPath",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmploymentOffers_ApplicationUserId",
                table: "EmploymentOffers",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_ApplicationUserId",
                table: "Certificates",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_AspNetUsers_ApplicationUserId",
                table: "Certificates",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmploymentOffers_AspNetUsers_ApplicationUserId",
                table: "EmploymentOffers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_AspNetUsers_ApplicationUserId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_EmploymentOffers_AspNetUsers_ApplicationUserId",
                table: "EmploymentOffers");

            migrationBuilder.DropIndex(
                name: "IX_EmploymentOffers_ApplicationUserId",
                table: "EmploymentOffers");

            migrationBuilder.DropIndex(
                name: "IX_Certificates_ApplicationUserId",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "TaskSubmissions");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "ContractSignedDate",
                table: "EmploymentOffers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Certificates");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SignedContractPath",
                table: "AspNetUsers");
        }
    }
}
