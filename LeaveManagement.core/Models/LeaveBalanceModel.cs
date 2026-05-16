using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.core.Models
{
    public class LeaveBalanceModel
    {
        public int Employee_ID { get; set; }

        public string Employee_Name { get; set; } = string.Empty;
        public int CL_Balance { get; set; }
        public int SL_Balance { get; set; }
        public int EL_Balance { get; set; }
    }
}
