using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement_API.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Please Enter Username")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
