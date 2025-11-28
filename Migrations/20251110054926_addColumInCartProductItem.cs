using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecom_Book.Migrations
{
    /// <inheritdoc />
    public partial class addColumInCartProductItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "User_Id",
                table: "CartProducts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "User_Id",
                table: "CartProducts");
        }
    }
}
