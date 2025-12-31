using IveTest.Dto;
using IveTest.Models;

namespace IveTest.ViewModels
{
    public class NewsCreateViewModel
    {
        public NewsCreateDto News {  get; set; }

        public List<IdolID> Idolcategory { get; set; }
    }
}
