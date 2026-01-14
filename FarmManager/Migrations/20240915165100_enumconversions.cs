using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmManager.Migrations
{
    /// <inheritdoc />
    public partial class enumconversions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename the existing column
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Orders",
                newName: "StatusOld");

            // Add a new column of type nvarchar(max)
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            // Convert the data
            migrationBuilder.Sql(@"
                UPDATE Orders
                SET Status = CASE StatusOld
                    WHEN 0 THEN 'Pending'
                    WHEN 1 THEN 'Processing'
                    WHEN 2 THEN 'Shipped'
                    WHEN 3 THEN 'OutForDelivery'
                    WHEN 4 THEN 'Delivered'
                    WHEN 5 THEN 'Cancelled'
                    ELSE 'Unknown'
                END");

            // Drop the old column
            migrationBuilder.DropColumn(
                name: "StatusOld",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Add back the integer column
            migrationBuilder.AddColumn<int>(
                name: "StatusOld",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Convert the data back to integers
            migrationBuilder.Sql(@"
                UPDATE Orders
                SET StatusOld = CASE Status
                    WHEN 'Pending' THEN 0
                    WHEN 'Processing' THEN 1
                    WHEN 'Shipped' THEN 2
                    WHEN 'OutForDelivery' THEN 3
                    WHEN 'Delivered' THEN 4
                    WHEN 'Cancelled' THEN 5
                    ELSE 0
                END");

            // Drop the string column
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Orders");

            // Rename the integer column back to Status
            migrationBuilder.RenameColumn(
                name: "StatusOld",
                table: "Orders",
                newName: "Status");
        }
    }
}
