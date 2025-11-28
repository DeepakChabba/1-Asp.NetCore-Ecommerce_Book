using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecom_Book.Migrations
{
    /// <inheritdoc />
    public partial class updateIn_orderModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Order_paymentReferance",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Order_paymentReferance",
                table: "Orders");
        }
    }
}
