using LeaveManagement.core.Models;

namespace LeaveManagement.core.Interfaces
{
    public interface ILeaveBalanceService
    {
        List<LeaveBalanceModel> GetLeaveBalance(
            int employeeId,
            int roleId
        );
    }
}