using LeaveManagement.core.Models;
using LeaveManagement.Core.Models;

namespace LeaveManagement.Core.Interfaces
{
    public interface ILeaveStatusService
    {
        List<LeaveStatusModel> GetLeaveStatus(
            int employeeId,
            int roleId
        );
    }
}