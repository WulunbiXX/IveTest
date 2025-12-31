namespace IveTest.Dto
{
    public class NewsEditDto
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public int rate { get; set; }
        public int dollers { get; set;}
        public DateTime UpdateTime { get; set; }
        public IFormFile File { get; set; }
    }
}
