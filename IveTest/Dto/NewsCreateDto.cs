namespace IveTest.Dto
{
    public class NewsCreateDto
    {
        public string Name { get; set; }
        public string Brand { get; set; }
        public int rate { get; set; }
        public int dollers { get; set;}
        public DateTime UpdateTime { get; set; }
        public int UpdateEmployeeId = 1;
        public int Click = 0;
    }
}
