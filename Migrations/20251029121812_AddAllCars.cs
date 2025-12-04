using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IntercityCarRental.Migrations
{
    /// <inheritdoc />
    public partial class AddAllCars : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageFile",
                value: "bmw.jpg");

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "DailyRate", "ImageFile", "IsAvailable", "Model", "PerKmRate", "Year" },
                values: new object[,]
                {
                    { 7, "Chevrolet", 17000m, "chevrolet.jpg", true, "Malibu", 70m, 2021 },
                    { 8, "Honda", 19000m, "honda.jpg", true, "Accord", 90m, 2022 },
                    { 9, "Lexus", 28000m, "lexus.jpg", true, "ES 350", 450m, 2023 },
                    { 10, "Mazda", 16000m, "mazda.jpg", true, "6", 80m, 2021 },
                    { 11, "Nissan", 15000m, "nissan.jpg", true, "Altima", 70m, 2022 },
                    { 12, "Volkswagen", 15500m, "vw.jpg", true, "Passat", 75m, 2020 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "Cars",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageFile",
                value: "m5.jpg");
        }
    }
}
