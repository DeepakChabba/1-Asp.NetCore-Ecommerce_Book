using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecom_Book.Migrations
{
    /// <inheritdoc />
    public partial class intialaddmodifycarttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "CartProducts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_CartProducts_CategoryId",
                table: "CartProducts",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartProducts_Categories_CategoryId",
                table: "CartProducts",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartProducts_Categories_CategoryId",
                table: "CartProducts");

            migrationBuilder.DropIndex(
                name: "IX_CartProducts_CategoryId",
                table: "CartProducts");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "CartProducts");
        }
    }
}
