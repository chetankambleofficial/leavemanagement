using System;
using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.Core.Models
{
    public class EmployeeManagement
    {
        public int Employee_ID { get; set; }

        [Required(ErrorMessage = "Please Enter Name")]
        public string Employee_Name { get; set; }

        public string Email_ID { get; set; }
        public string Phone { get; set; }

        public DateTime? DOB { get; set; }
        public DateTime? DOJ { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }

        public int? Role_ID { get; set; }
        public int? Designation_ID { get; set; }
        public int? Reporting_To { get; set; }

        // for display only (grid / dropdown text)
        public string Role_Name { get; set; }
        public string Designation_Name { get; set; }
        public string Reporting_Manager { get; set; }

        public int Created_By { get; set; }
    }
}