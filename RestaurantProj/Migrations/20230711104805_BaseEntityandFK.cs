using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantProj.Migrations
{
    /// <inheritdoc />
    public partial class BaseEntityandFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserInfoId",
                table: "UsersInfo",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TableId",
                table: "Tables",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "Roles",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "OrderDetailId",
                table: "OrderDetails",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "UsersInfo",
                newName: "UserInfoId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Tables",
                newName: "TableId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Roles",
                newName: "RoleId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "OrderDetails",
                newName: "OrderDetailId");
        }
    }
}
