using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntercityCarRental.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreCars2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageFile",
                value: "hunday.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageFile",
                value: "hyundai.jpg");
        }
    }
}
