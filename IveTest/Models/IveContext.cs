using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;

namespace IveTest.Models
{
    public partial class IveContext : DbContext
    {
        public IveContext(DbContextOptions<IveContext> options) : base(options)
        {
        }

        public DbSet<Basic_Ive> Basic_Ives { get; set; }

        public DbSet<IdolID> IdolIDs { get; set; }

        public DbSet<Employee> Employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Basic_Ive>().HasData(
                new Basic_Ive { Basic_IveID = new Guid("43748f7f-9927-4fd0-9889-ae7168d79c62"), IdolName = "JANGWONYOUNG", Contents = "IveMembership", Birth = "2004-08-31", IdolId = 2, UpdateTime = DateTime.Parse("2025-09-23 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true},
                new Basic_Ive { Basic_IveID = new Guid("7c97fc27-699e-45c4-8e20-f732354d33b9"), IdolName = "ANYUJIN", Contents = "IveMembership", Birth = "2003-09-01", IdolId = 2, UpdateTime = DateTime.Parse("2025-09-23 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new Basic_Ive { Basic_IveID = new Guid("a328c11a-f1bf-490d-b141-ccebac9ad110"), IdolName = "REI", Contents = "IveMembership", Birth = "2004-02-03", IdolId = 2, UpdateTime = DateTime.Parse("2025-09-23 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new Basic_Ive { Basic_IveID = new Guid("b2c6be7d-e357-454f-8fa8-5337dbec7f62"), IdolName = "LIZ", Contents = "IveMembership", Birth = "2004-11-21", IdolId = 2, UpdateTime = DateTime.Parse("2025-09-23 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new Basic_Ive { Basic_IveID = new Guid("eb056a0e-4196-404a-9cb0-a049829455b2"), IdolName = "GAEUL", Contents = "IveMembership", Birth = "2002-09-24", IdolId = 2, UpdateTime = DateTime.Parse("2025-09-23 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true },
                new Basic_Ive { Basic_IveID = new Guid("f83bf950-30db-4911-97dd-813ab3111a2b"), IdolName = "LEESEO", Contents = "IveMembership", Birth = "2007-02-21", IdolId = 2, UpdateTime = DateTime.Parse("2025-09-23 00:00:00"), UpdateEmployeeId = 1, Click = 0, Enable = true }
             );

            modelBuilder.Entity<Basic_Ive>(entity =>
            {
                entity.Property(e => e.Basic_IveID).HasDefaultValueSql("(newid())");
                entity.Property(e => e.Contents).IsRequired().HasMaxLength(250); ;
                entity.Property(e => e.Birth).IsRequired().HasMaxLength(10);
                entity.Property(e => e.UpdateTime).
                HasDefaultValueSql("(getdate())").
                HasColumnType("datetime");
                entity.Property(e => e.Enable).HasDefaultValue(true);
            });


            modelBuilder.Entity<IdolID>().HasData(
                new IdolID { Id = 1, Name = "IU" },
                new IdolID { Id = 2, Name = "IVE" }
            );

            modelBuilder.Entity<IdolID>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);  
            });

            modelBuilder.Entity<Employee>().HasData(
                new Employee { EmployeeId = 1, EmployeeName = "Wulunpi", Account = "kenny", Password = "wu060053" },
                new Employee { EmployeeId = 2, EmployeeName = "Kyt", Account = "kyt", Password = "77777777" },
                new Employee { EmployeeId = 3, EmployeeName = "Roger", Account = "Roger9527", Password = "123456" }
            );

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.Property(e => e.EmployeeName).IsRequired().HasMaxLength(50);
            });
        }
    }
}
