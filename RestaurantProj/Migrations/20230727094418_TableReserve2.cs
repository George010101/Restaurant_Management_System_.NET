using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantProj.Migrations
{
    /// <inheritdoc />
    public partial class TableReserve2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Reserved",
                table: "Tables",
                newName: "ReserveStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReserveStatus",
                table: "Tables",
                newName: "Reserved");
        }
    }
}
