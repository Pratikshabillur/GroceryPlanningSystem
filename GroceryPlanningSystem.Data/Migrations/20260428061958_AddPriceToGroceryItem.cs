using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryPlanningSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceToGroceryItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "GroceryItems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "GroceryItems");
        }
    }
}
