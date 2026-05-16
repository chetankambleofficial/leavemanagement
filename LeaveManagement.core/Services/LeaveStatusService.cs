using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;
using LeaveManagement.Core.Interfaces;


namespace LeaveManagement.Core.Services
{
    public class LeaveStatusService
        : ILeaveStatusService
    {
        private readonly ILeaveStatusRepository _repository;

        public LeaveStatusService(
            ILeaveStatusRepository repository)
        {
            _repository = repository;
        }

        public List<LeaveStatusModel> GetLeaveStatus(
            int employeeId,
            int roleId)
        {
            return _repository.GetLeaveStatus(
                employeeId,
                roleId
            );
        }
    }
}