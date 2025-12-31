using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IveTest.Migrations.Cloth
{
    /// <inheritdoc />
    public partial class AddNewItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("05ab0de5-7355-bfa1-1353-0421806dcad3"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("befccdaf-8539-7037-aec4-c601959654cb"));

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("203a4552-23fa-4ff7-0f78-8788a3f03623"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Leather jacket", "adidas", 7800 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Leather jacket", "Matin Kim", 7870 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"),
                columns: new[] { "brand", "dollers" },
                values: new object[] { "NewBalance", 7790 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Leather jacket", "CTBRZ", 7400 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Leather jacket", "BAPE", 8080 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Leather jacket", "CTBRZ", 7979 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("203a4552-23fa-4ff7-0f78-8788a3f03623"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Pertex® Overdyed Jacket", "CTBRZ", 780 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Shark Full Zip Hoodie", "BAPE", 787 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"),
                columns: new[] { "brand", "dollers" },
                values: new object[] { " CTBRZ", 777 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "IU's Pick- 740", "NewBalance", 740 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "lettered knit zip-up jacket", "Matin Kim", 800 });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"),
                columns: new[] { "Name", "brand", "dollers" },
                values: new object[] { "Cortoon Astronaut T-shirt", "adidas", 790 });

            migrationBuilder.InsertData(
                table: "ClothMenus",
                columns: new[] { "Id", "Click", "Enable", "Name", "UpdateEmployeeId", "UpdateTime", "brand", "dollers", "rate" },
                values: new object[,]
                {
                    { new Guid("05ab0de5-7355-bfa1-1353-0421806dcad3"), 0, true, "Cortoon Astronaut T-shirt", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "MUCENT", 789, 5 },
                    { new Guid("befccdaf-8539-7037-aec4-c601959654cb"), 0, true, "Ludmilla Icon Coat", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Max Mara", 888, 5 }
                });
        }
    }
}
