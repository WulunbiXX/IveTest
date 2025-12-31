using Microsoft.EntityFrameworkCore;

namespace IveTest.Models
{
    public partial class ClothContext : DbContext
    {
        public ClothContext(DbContextOptions<ClothContext> options) : base(options)
        {
        }

        public DbSet<ClothMenu> ClothMenus { get; set; }

        public DbSet<BlogMenu> BlogMenus { get; set; }

        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClothMenu>().HasData(
                new ClothMenu { Id = new Guid("645bdc64-7888-c196-41a3-52e633b55b5f"), Name = "U471AI New Balance", brand = "NewBalance", rate = 5, dollers = 7790, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("a3f52f1b-841d-6e34-0e81-c7663b0e62bc"), Name = "leather jacket", brand = "Lunbi", rate = 5, dollers = 7400, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("fa4eac02-8077-584e-2c5b-cec71d4c255c"), Name = "Miyeon x CTBRZ Collection", brand = "CTBRZ", rate = 5, dollers = 7979, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("203a4552-23fa-4ff7-0f78-8788a3f03623"), Name = "Leather jacket", brand = "adidas", rate = 5, dollers = 7800, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("d810de5c-d320-cec0-fb8d-7caaa237c11b"), Name = "IU's Pick - 1000", brand = "NewBalance", rate = 5, dollers = 8080, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("46078c02-02e2-9c82-ba45-8c77ad201ac4"), Name = "camel coat", brand = "Max Mara", rate = 5, dollers = 7870, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("182847bc-23c9-e5a6-41ec-8c2f1fd01be1"), Name = "Shark Full Zip Hoodie", brand = "BAPE", rate = 5, dollers = 8000, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new ClothMenu { Id = new Guid("6642047d-6ea3-9a92-b09c-c187b210d560"), Name = "Matin Kim x NINGNING", brand = "Matin Kim", rate = 5, dollers = 7777, UpdateTime = DateTime.Parse("2025-12-21 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true }
             );

            modelBuilder.Entity<ClothMenu>(entity =>
            {
                entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
                entity.Property(e => e.Name).IsRequired().HasMaxLength(250);
                entity.Property(e => e.brand).IsRequired().HasMaxLength(10);
                entity.Property(e => e.UpdateTime).
                HasDefaultValueSql("(getdate())").
                HasColumnType("datetime");
                entity.Property(e => e.Enable).HasDefaultValue(true);
            });


            modelBuilder.Entity<BlogMenu>().HasData(
                new BlogMenu
                {
                    Id = 1,
                    ContextTitle = "Lunbi宣布Mi Yeon趙美延成為全球品牌形象代言人",
                    ContextDetail = "Lunbi宣布，韓國K-pop女團(G)I-DLE成員Mi Yeon（趙美延）正式成為Lunbi形象代言人。並將於12月30日正式發布的2023冬季宣傳廣告中首次亮相。\r\n\r\n“Mi Yeon由內而外散發著令人難以抗拒的吸引力。無論是她卓越的音樂才華、還是獨特的個人風格，都與Lunbi充滿自信活力、富有創造力的精神完美契合。我們很高興她能夠加入Lunbi這個大家庭。“",
                    UpdateEmployeeId = 1,
                    Click = 0
                },
                new BlogMenu
                {
                    Id = 2,
                    ContextTitle = "WUYL Runner 新品介紹",
                    ContextDetail = "WUYL Runner 調和誇張比例和極簡手法，呈現獨樹一格的概念設計。全新輪廓運用線條分明的全掌 FuelCell 中底和一系列波浪元素圍繞低調的針織鞋面，蘊含流暢動感。取材自傳統鞋款的各元素經過改造，降低原有辨識度，以零違和的方式融入新設計。WUYL Runner 志在成為令人熟悉的時尚標配，同時探索經典跑鞋設計的極限。 ",
                    UpdateEmployeeId = 1,
                    Click = 0
                },
                new BlogMenu
                {
                    Id = 3,
                    ContextTitle = "Kenny × Lun-bi｜男女共穿的日常穿搭提案",
                    ContextDetail = "kenny 源自英文 肯尼，意為「帥的恰如其分」。 這樣的設計理念，正呼應 Lun-bi 一直以來所相信的穿搭價值——不被流行牽著走，而是在日常中，找到最適合自己的樣子",
                    UpdateEmployeeId = 1,
                    Click = 0
                },
                new BlogMenu
                {
                    Id = 4,
                    ContextTitle = "|| Old Western Denim || 率性氣場 西部荒野丹寧穿搭來襲!!",
                    ContextDetail = "在西部廣袤的土地一群熱情無畏的開拓者所流傳下來的穿搭風格為現在的西部牛仔奠定了基礎!!現在就一起探索19世紀那些騎馬奔馳於廣袤峽谷、草原間的遊牧牛仔流傳下來的樣貌吧！",
                    UpdateEmployeeId = 1,
                    Click = 0
                },
                new BlogMenu
                {
                    Id = 5,
                    ContextTitle = "穿搭風格選品：牢大同款和blog精選",
                    ContextDetail = "經典的籃球包變奏就變成眾明星焦點包款！Manba men's圓弧軸集、柔軟的皮革搭配復古精緻金屬扣環皮帶點綴，正面壓印上冰紅茶logo細節，並保留背面巴巴穿過的設計。What can i say，讓所有Manba men's輕盈提起奢華內斂的質感。",
                    UpdateEmployeeId = 1,
                    Click = 0
                },
                new BlogMenu
                {
                    Id = 6,
                    ContextTitle = "Go Big or Go Exquisite",
                    ContextDetail = "這個秋冬大包熱潮似乎仍然沒有要冷卻下來，事實上和夏季的輕薄短版衣著相比，冬季的厚重衣物、長版大衣和大包的搭配更有和諧之感。流浪包、大托特這種寬鬆的廓型，更是與秋冬的蕭瑟景色互相襯托。今天就從如何在甫推出之際就佔盡各大女星的社群版面說起，或許你就更有理由愛上這顆看似過於誇張的巨大包款",
                    UpdateEmployeeId = 1,
                    Click = 0
                }
            );

            modelBuilder.Entity<BlogMenu>(entity =>
            {
                entity.Property(e => e.ContextTitle).IsRequired().HasMaxLength(250);
                entity.Property(e => e.ContextDetail).IsRequired().HasColumnType("nvarchar(max)");
                entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())").HasColumnType("datetime");// 自動填入系統時間
                entity.Property(e => e.UpdateDate).HasColumnType("datetime"); // 不設定 default value
            });

            modelBuilder.Entity<Role>().HasData(
                new Role { EmployeeId = 1, Name = "user", RoleId = 1 },
                new Role { EmployeeId = 1, Name = "Edit", RoleId = 2 },
                new Role { EmployeeId = 2, Name = "user", RoleId = 3 }
                );
        }
    }
}
