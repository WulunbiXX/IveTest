namespace IveTest.Dto
{
    public class NewsDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string brand { get; set; } //牌子

        public int rate { get; set; }

        public int dollers { get; set; }

        public DateTime UpdateTime { get; set; }

        public string UpdateEmployeeName { get; set; }

        public int Click { get; set; }
    }
}
