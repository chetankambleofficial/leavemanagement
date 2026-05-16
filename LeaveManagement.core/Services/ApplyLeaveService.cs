using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;

namespace LeaveManagement.core.Services
{
    public class ApplyLeaveService : IApplyLeaveService
    {
        private readonly IApplyLeaveRepository _repository;

        public ApplyLeaveService(IApplyLeaveRepository repository)
        {
            _repository = repository;
        }

        public int ApplyLeave(ApplyLeave leave)
        {
            return _repository.ApplyLeave(leave);
        }
    }
}