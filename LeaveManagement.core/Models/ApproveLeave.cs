using System;

namespace LeaveManagement.Core.Models
{
    public class ApproveLeaveModel
    {
        public int Employee_Leave_Details_ID { get; set; }

        public int Employee_ID { get; set; }

        public int Leave_Type_ID { get; set; }

        public DateTime From_Date { get; set; }

        public DateTime To_Date { get; set; }

        public int No_Of_Days { get; set; }

        public bool IsApproved { get; set; }

        public bool IsRejected { get; set; }
    }
}