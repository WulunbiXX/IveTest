namespace IveTest.Dto
{
    public class ClothsDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string brand { get; set; } //牌子

        public int Quantity { get; set; } // 數量

        public int rate { get; set; }

        public int dollers { get; set; }

        public DateTime UpdateTime { get; set; }

        public int UpdateEmployeeId { get; set; }

        public int Click { get; set; }

        public List<string> RandomImages { get; set; } // 新增，用來存隨機挑選的圖片路徑
    }
}
