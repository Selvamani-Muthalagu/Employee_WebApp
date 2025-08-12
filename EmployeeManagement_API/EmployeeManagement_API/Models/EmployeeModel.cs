using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement_API.Models
{
    public class EmployeeModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please Enter FirstName")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter LastName")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please Enter Email")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please Enter Phone")]
        public string Phone { get; set; }  =  string.Empty;
        [Required(ErrorMessage = "Please Enter Department")]
        public string Department { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please Enter Designation")]
        public string Designation { get; set; } = string.Empty;
        [Required(ErrorMessage = "Please Enter DateOfJoining")]
        public DateTime DateOfJoining { get; set; } 

    }
}
