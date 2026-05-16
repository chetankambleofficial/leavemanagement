using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.core.Models
{
    public class LoginModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Enter Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Enter Password")]
        public string Password { get; set; }

        public int RoleId { get; set; }
    }
}