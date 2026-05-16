using LeaveManagement.core.Models;
using LeaveManagement.Core.Models;

namespace LeaveManagement.Core.Interfaces
{
    public interface IApproveLeaveRepository
    {
        List<ApproveLeaveModel> GetPendingLeaves();

        int ApproveLeave(int leaveId, int userId, int roleId);

        int RejectLeave(int leaveId, int userId, int roleId);

        LeaveBalanceModel GetLeaveBalance(int employeeId);
    }
}