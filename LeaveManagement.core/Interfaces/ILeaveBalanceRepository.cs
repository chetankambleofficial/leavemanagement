using LeaveManagement.core.Models;

namespace LeaveManagement.core.Interfaces
{
    public interface ILeaveBalanceRepository
    {
        List<LeaveBalanceModel> GetLeaveBalance(
            int employeeId,
            int roleId
        );
    }
}