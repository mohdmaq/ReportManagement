using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReportsManagement.Migrations
{
    /// <inheritdoc />
    public partial class ParameterNameChangeOfWarrantyDurationToWarrantyEndDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WarrantyDuration",
                table: "Reports",
                newName: "WarrantyEndDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WarrantyEndDate",
                table: "Reports",
                newName: "WarrantyDuration");
        }
    }
}
