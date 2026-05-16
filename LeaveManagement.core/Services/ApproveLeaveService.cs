using LeaveManagement.core.Models;
using LeaveManagement.Core.Interfaces;
using LeaveManagement.Core.Models;

namespace LeaveManagement.Core.Services
{
    public class ApproveLeaveService : IApproveLeaveService
    {
        private readonly IApproveLeaveRepository _repository;

        public ApproveLeaveService(IApproveLeaveRepository repository)
        {
            _repository = repository;
        }

        public List<ApproveLeaveModel> GetPendingLeaves()
        {
            return _repository.GetPendingLeaves();
        }

        public int ApproveLeave(int leaveId, int userId, int roleId)
        {
            return _repository.ApproveLeave(leaveId, userId, roleId);
        }

        public int RejectLeave(int leaveId, int userId, int roleId)
        {
            return _repository.RejectLeave(leaveId, userId, roleId);
        }

        public LeaveBalanceModel GetLeaveBalance(int employeeId)
        {
            return _repository.GetLeaveBalance(employeeId);
        }
    }
}