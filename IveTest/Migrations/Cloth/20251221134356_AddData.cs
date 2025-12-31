using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IveTest.Migrations.Cloth
{
    /// <inheritdoc />
    public partial class AddData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ClothMenu",
                table: "ClothMenu");

            migrationBuilder.RenameTable(
                name: "ClothMenu",
                newName: "ClothMenus");

            migrationBuilder.AlterColumn<string>(
                name: "brand",
                table: "ClothMenus",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateTime",
                table: "ClothMenus",
                type: "datetime",
                nullable: false,
                defaultValueSql: "(getdate())",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ClothMenus",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "Enable",
                table: "ClothMenus",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ClothMenus",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "(newid())",
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClothMenus",
                table: "ClothMenus",
                column: "Id");

            migrationBuilder.InsertData(
                table: "ClothMenus",
                columns: new[] { "Id", "Click", "Enable", "Name", "UpdateEmployeeId", "UpdateTime", "brand", "dollers", "rate" },
                values: new object[,]
                {
                    { new Guid("203a4552-23fa-4ff7-0f78-8788a3f03623"), 0, true, "Cortoon Astronaut T-shirt", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimmy Choo ", 78, 5 },
                    { new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"), 0, true, "Cortoon Astronaut T-shirt", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimmy Choo ", 78, 5 },
                    { new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"), 0, true, "Cortoon Astronaut T-shirt", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimmy Choo ", 78, 5 },
                    { new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"), 0, true, "Cortoon Astronaut Pants", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimmy Choo ", 77, 5 },
                    { new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"), 0, true, "Cortoon Astronaut Pants", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimmy Choo ", 80, 5 },
                    { new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"), 0, true, "Cortoon Astronaut T-shirt", 1, new DateTime(2025, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jimmy Choo ", 79, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ClothMenus",
                table: "ClothMenus");

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("203a4552-23fa-4ff7-0f78-8788a3f03623"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"));

            migrationBuilder.DeleteData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"));

            migrationBuilder.RenameTable(
                name: "ClothMenus",
                newName: "ClothMenu");

            migrationBuilder.AlterColumn<string>(
                name: "brand",
                table: "ClothMenu",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateTime",
                table: "ClothMenu",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldDefaultValueSql: "(getdate())");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ClothMenu",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<bool>(
                name: "Enable",
                table: "ClothMenu",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ClothMenu",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "(newid())");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ClothMenu",
                table: "ClothMenu",
                column: "Id");
        }
    }
}
