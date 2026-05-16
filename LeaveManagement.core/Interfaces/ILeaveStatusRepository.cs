using LeaveManagement.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveManagement.core.Interfaces
{
    public interface ILeaveStatusRepository
    {
        List<LeaveStatusModel> GetLeaveStatus(int employeeId, int roleId);
    }
}
