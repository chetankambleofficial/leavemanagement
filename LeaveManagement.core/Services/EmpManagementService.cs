using LeaveManagement.Core.Interfaces;
using LeaveManagement.Core.Models;
using System.Collections.Generic;

namespace LeaveManagement.Core.Services
{
    public class EmpManagementService : IEmpManagementService
    {
        private readonly IEmpManagementRepository _repo;

        public EmpManagementService(IEmpManagementRepository repo)
        {
            _repo = repo;
        }

        public List<EmployeeManagement> GetEmployees()
            => _repo.GetEmployees();

        public EmployeeManagement GetEmployeeById(int id)
            => _repo.GetEmployeeById(id);

        public int AddEmployee(EmployeeManagement model)
            => _repo.AddEmployee(model);

        public int UpdateEmployee(EmployeeManagement model)
            => _repo.UpdateEmployee(model);

        public List<Roles> GetRoles()
            => _repo.GetRoles();

        public List<Designation> GetDesignations()
            => _repo.GetDesignations();

        public List<EmployeeManagement> GetManagers()
            => _repo.GetManagers();
    }
}