using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IveTest.Migrations
{
    /// <inheritdoc />
    public partial class AddData3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("43748f7f-9927-4fd0-9889-ae7168d79c62"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2004-08-31", "JANGWONYOUNG" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("7c97fc27-699e-45c4-8e20-f732354d33b9"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2003-09-01", "ANYUJIN" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("a328c11a-f1bf-490d-b141-ccebac9ad110"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2004-02-03", "REI" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("b2c6be7d-e357-454f-8fa8-5337dbec7f62"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2004-11-21", "LIZ" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("f83bf950-30db-4911-97dd-813ab3111a2b"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2007-02-21", "LEESEO" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("43748f7f-9927-4fd0-9889-ae7168d79c62"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2003-09-01", "ANYUJIN" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("7c97fc27-699e-45c4-8e20-f732354d33b9"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2004-08-31", "JANGWONYOUNG" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("a328c11a-f1bf-490d-b141-ccebac9ad110"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2004-11-21", "LIZ" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("b2c6be7d-e357-454f-8fa8-5337dbec7f62"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2007-02-21", "LEESEO" });

            migrationBuilder.UpdateData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("f83bf950-30db-4911-97dd-813ab3111a2b"),
                columns: new[] { "Birth", "IdolName" },
                values: new object[] { "2004-02-03", "REI" });
        }
    }
}
