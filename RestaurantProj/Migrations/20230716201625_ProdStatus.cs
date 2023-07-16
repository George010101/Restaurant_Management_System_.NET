using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantProj.Migrations
{
    /// <inheritdoc />
    public partial class ProdStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductStatus",
                table: "OrderDetails",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductStatus",
                table: "OrderDetails");
        }
    }
}
