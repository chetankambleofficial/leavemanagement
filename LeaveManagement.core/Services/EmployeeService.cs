//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using System.Collections.Generic;

//namespace LeaveManagement.core.Services
//{
//    public class EmployeeService : IEmployeeService
//    {
//        private readonly IEmployeeRepository _employeeRepository;

//        public EmployeeService(
//            IEmployeeRepository employeeRepository)
//        {
//            _employeeRepository = employeeRepository;
//        }

//        public List<Employee> GetAllEmployees(
//            string? employeeName,
//            string? emailId,
//            string? phone)
//        {
//            return _employeeRepository.GetAllEmployees(
//                employeeName,
//                emailId,
//                phone);
//        }

//        public int InsertEmployee(Employee employee)
//        {
//            return _employeeRepository.InsertEmployee(employee);
//        }

//        public int UpdateEmployee(Employee employee)
//        {
//            return _employeeRepository.UpdateEmployee(employee);
//        }

//        public int DeleteEmployee(
//            int employeeId,
//            int modifiedBy)
//        {
//            return _employeeRepository.DeleteEmployee(
//                employeeId,
//                modifiedBy);
//        }
//    }
//}