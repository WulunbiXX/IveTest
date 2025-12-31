using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace IveTest.Models
{
    public partial class Basic_Ive
    {
        public Guid Basic_IveID { get; set; }

        public string IdolName { get; set; }

        public string Contents {  get; set; }

        public string  Birth {  get; set; }

        public int IdolId { get; set; }

        public DateTime UpdateTime { get; set; }

        public int UpdateEmployeeId { get; set; }

        public int Click {  get; set; }

        public bool Enable {  get; set; }

    }
}
