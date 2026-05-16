using LeaveManagement.Core.Models;
using System.Collections.Generic;

namespace LeaveManagement.Core.Interfaces
{
    public interface IEmpManagementRepository
    {
        List<EmployeeManagement> GetEmployees();

        EmployeeManagement GetEmployeeById(int id);

        int AddEmployee(EmployeeManagement model);

        int UpdateEmployee(EmployeeManagement model);

        List<Roles> GetRoles();

        List<Designation> GetDesignations();

        List<EmployeeManagement> GetManagers();
    }
}