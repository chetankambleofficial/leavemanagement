using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;

namespace LeaveManagement.core.Services
{
    public class LeaveBalanceService : ILeaveBalanceService
    {
        private readonly ILeaveBalanceRepository _repository;

        public LeaveBalanceService(
            ILeaveBalanceRepository repository
        )
        {
            _repository = repository;
        }

        public List<LeaveBalanceModel> GetLeaveBalance(
            int employeeId,
            int roleId
        )
        {
            return _repository.GetLeaveBalance(
                employeeId,
                roleId
            );
        }
    }
}