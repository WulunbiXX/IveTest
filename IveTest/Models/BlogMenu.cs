namespace IveTest.Models
{
    public class BlogMenu
    {
        public int Id { get; set; }

        public string ContextTitle { get; set; }

        public string ContextDetail { get; set; }

        public DateTime CreateDate { get; set; } // 建立時間

        public DateTime? UpdateDate { get; set; } // 更新時間，可為 null

        public int UpdateEmployeeId { get; set; }

        public int Click { get; set; }

    }
}
