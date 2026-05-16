using System.ComponentModel.DataAnnotations;

namespace LeaveManagement.core.Models
{
    public class ApplyLeave
    {
        public int ApplyLeaveId { get; set; }

        public int EmployeeId { get; set; }

        public int LeaveTypeId { get; set; }

        [Required (ErrorMessage="Please enter the date")]
        public DateTime FromDate { get; set; }

        [Required(ErrorMessage = "Please enter the date")]
        public DateTime ToDate { get; set; }

        public decimal NoOfDays { get; set; }

        public string Status { get; set; }

        public int CreatedBy { get; set; }
    }
}