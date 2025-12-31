namespace IveTest.Models
{
    public class ClothMenu
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string brand { get; set; } //牌子

        public int rate { get; set; }

        public int dollers { get; set; }

        public DateTime UpdateTime { get; set; }

        public int UpdateEmployeeId { get; set; }

        public int Click { get; set; }

        public bool Enable { get; set; }
    }
}
