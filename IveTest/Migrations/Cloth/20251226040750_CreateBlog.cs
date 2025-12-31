using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IveTest.Migrations.Cloth
{
    /// <inheritdoc />
    public partial class CreateBlog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlogMenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContextTitle = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ContextDetail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdateDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UpdateEmployeeId = table.Column<int>(type: "int", nullable: false),
                    Click = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogMenus", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BlogMenus",
                columns: new[] { "Id", "Click", "ContextDetail", "ContextTitle", "UpdateDate", "UpdateEmployeeId" },
                values: new object[,]
                {
                    { 1, 0, "Lunbi宣布，韓國K-pop女團(G)I-DLE成員Mi Yeon（趙美延）正式成為Lunbi形象代言人。並將於12月30日正式發布的2023冬季宣傳廣告中首次亮相。\r\n\r\n“Mi Yeon由內而外散發著令人難以抗拒的吸引力。無論是她卓越的音樂才華、還是獨特的個人風格，都與Lunbi充滿自信活力、富有創造力的精神完美契合。我們很高興她能夠加入Lunbi這個大家庭。“", "Lunbi宣布Mi Yeon趙美延成為全球品牌形象代言人", null, 1 },
                    { 2, 0, "WUYL Runner 調和誇張比例和極簡手法，呈現獨樹一格的概念設計。全新輪廓運用線條分明的全掌 FuelCell 中底和一系列波浪元素圍繞低調的針織鞋面，蘊含流暢動感。取材自傳統鞋款的各元素經過改造，降低原有辨識度，以零違和的方式融入新設計。WUYL Runner 志在成為令人熟悉的時尚標配，同時探索經典跑鞋設計的極限。 ", "WUYL Runner 新品介紹", null, 1 },
                    { 3, 0, "kenny 源自英文 肯尼，意為「帥的恰如其分」。 這樣的設計理念，正呼應 Lun-bi 一直以來所相信的穿搭價值——不被流行牽著走，而是在日常中，找到最適合自己的樣子", "Kenny × Lun-bi｜男女共穿的日常穿搭提案", null, 1 },
                    { 4, 0, "在西部廣袤的土地一群熱情無畏的開拓者所流傳下來的穿搭風格為現在的西部牛仔奠定了基礎!!現在就一起探索19世紀那些騎馬奔馳於廣袤峽谷、草原間的遊牧牛仔流傳下來的樣貌吧！", "|| Old Western Denim || 率性氣場 西部荒野丹寧穿搭來襲!!", null, 1 },
                    { 5, 0, "經典的籃球包變奏就變成眾明星焦點包款！Manba men's圓弧軸集、柔軟的皮革搭配復古精緻金屬扣環皮帶點綴，正面壓印上冰紅茶logo細節，並保留背面巴巴穿過的設計。What can i say，讓所有Manba men's輕盈提起奢華內斂的質感。", "穿搭風格選品：牢大同款和blog精選", null, 1 },
                    { 6, 0, "這個秋冬大包熱潮似乎仍然沒有要冷卻下來，事實上和夏季的輕薄短版衣著相比，冬季的厚重衣物、長版大衣和大包的搭配更有和諧之感。流浪包、大托特這種寬鬆的廓型，更是與秋冬的蕭瑟景色互相襯托。今天就從如何在甫推出之際就佔盡各大女星的社群版面說起，或許你就更有理由愛上這顆看似過於誇張的巨大包款", "Go Big or Go Exquisite", null, 1 }
                });

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"),
                column: "brand",
                value: "Lunbi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogMenus");

            migrationBuilder.UpdateData(
                table: "ClothMenus",
                keyColumn: "Id",
                keyValue: new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"),
                column: "brand",
                value: "CTBRZ");
        }
    }
}
