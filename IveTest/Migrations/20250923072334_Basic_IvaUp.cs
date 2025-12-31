using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IveTest.Migrations
{
    /// <inheritdoc />
    public partial class Basic_IvaUp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("34ec63af-2c5d-4691-a0cf-74d7f40b0bd5"));

            migrationBuilder.DeleteData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("35c8562d-add5-4c28-9ce4-e410d6ae513e"));

            migrationBuilder.DeleteData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("41f4d365-4dad-4c7e-a887-200aaeb12eee"));

            migrationBuilder.DeleteData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("97c3ecf4-2ba5-4eb3-a890-82a90ef449be"));

            migrationBuilder.DeleteData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("f18c275d-586e-491d-9482-4ab8723d5564"));

            migrationBuilder.DeleteData(
                table: "Basic_Ives",
                keyColumn: "Basic_IveID",
                keyValue: new Guid("febe6d09-45f3-461a-8e7b-d2f888dc088a"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Basic_Ives",
                columns: new[] { "Basic_IveID", "Birth", "Click", "Contents", "Enable", "IdolId", "IdolName", "UpdateEmployeeId", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("34ec63af-2c5d-4691-a0cf-74d7f40b0bd5"), "2004-11-21", 0, "IveMembership", true, 2, "LIZ", 1, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("35c8562d-add5-4c28-9ce4-e410d6ae513e"), "2004-02-03", 0, "IveMembership", true, 2, "REI", 1, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("41f4d365-4dad-4c7e-a887-200aaeb12eee"), "2003-09-01", 0, "IveMembership", true, 2, "ANYUJIN", 1, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("97c3ecf4-2ba5-4eb3-a890-82a90ef449be"), "2007-02-21", 0, "IveMembership", true, 2, "LEESEO", 1, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("f18c275d-586e-491d-9482-4ab8723d5564"), "2002-09-24", 0, "IveMembership", true, 2, "GAEUL", 1, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("febe6d09-45f3-461a-8e7b-d2f888dc088a"), "2004-08-31", 0, "IveMembership", true, 2, "JANGWONYOUNG", 1, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }
    }
}
