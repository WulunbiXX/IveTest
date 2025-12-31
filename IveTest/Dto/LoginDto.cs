using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IveTest.Dto
{
    public class LoginDto
    {
        [DisplayName("帳號")]
        public string Account { get; set; }

        [DisplayName("密碼")]
        public string Password { get; set; }
    }
}
