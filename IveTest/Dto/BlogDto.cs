namespace IveTest.Dto
{
    public class BlogDto
    {
        public int Id { get; set; }

        public string ContextTitle { get; set; }

        public string ContextDetail { get; set; }

        public DateTime CreateDate { get; set; } // 建立時間

        public int Click { get; set; }
    }
}
