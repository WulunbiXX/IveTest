using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IveTest.Migrations.Cloth
{
    /// <inheritdoc />
    public partial class UpdateClothing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"),
                columns: new[] { "Name", "brand" },
                values: new object[] { "camel coat", "Max Mara" });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"),
                column: "Name",
                value: "U471AI New Balance");

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"),
                column: "Name",
                value: "leather jacket");

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"),
                columns: new[] { "Name", "brand" },
                values: new object[] { "IU's Pick - 1000", "NewBalance" });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"),
                column: "Name",
                value: "Miyeon x CTBRZ Collection");

            migrationBuilder.InsertData(
                table: "ClothMenus",
                columns: new[] { "Id", "Click", "Enable", "Name", "UpdateEmployeeId", "UpdateTime", "brand", "dollers", "rate" },
                values: new object[,]
                {
                    { new Guid("182847bc-23c9-e5a6-41ec-8c2f1fd01be1"), 0, true, "Shark Full Zip Hoodie", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "BAPE", 8000, 5 },
                    { new Guid("6642047d-6ea3-9a92-b09c-c187b210d560"), 0, true, "Matin Kim x NINGNING", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Matin Kim", 7777, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("182847bc-23c9-e5a6-41ec-8c2f1fd01be1"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("6642047d-6ea3-9a92-b09c-c187b210d560"));

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"),
                columns: new[] { "Name", "brand" },
                values: new object[] { "Leather jacket", "Matin Kim" });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"),
                column: "Name",
                value: "Leather jacket");

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"),
                column: "Name",
                value: "Leather jacket");

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"),
                columns: new[] { "Name", "brand" },
                values: new object[] { "Leather jacket", "BAPE" });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"),
                column: "Name",
                value: "Leather jacket");
        }
    }
}
