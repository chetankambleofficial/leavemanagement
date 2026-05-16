using System;

namespace LeaveManagement.core.Models
{
    public class LeaveStatusModel
    {
        public int Employee_Leave_Details_ID { get; set; }

        public int Employee_ID { get; set; }

        public int Leave_Type_ID { get; set; }

        public string Leave_Type_Name { get; set; } = string.Empty;

        public DateTime From_Date { get; set; }

        public DateTime To_Date { get; set; }

        public int No_Of_Days { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}