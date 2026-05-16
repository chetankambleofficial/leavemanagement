
//using Dapper;
//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using LeaveManagement.Utilities.Helper;
//using System.Data;

//namespace LeaveManagement.infrastructure.Repositories
//{
//    public class EmployeeRepository : IEmployeeRepository
//    {
//        private readonly DbHelper _dbHelper;

//        public EmployeeRepository(
//            DbHelper dbHelper)
//        {
//            _dbHelper = dbHelper;
//        }

//        public List<Employee> GetAllEmployees(
//            string? employeeName,
//            string? emailId,
//            string? phone)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Query<Employee>(
//                "SP_Employee_GetAll",
//                new
//                {
//                    EmployeeName =
//                        employeeName,

//                    EmailId =
//                        emailId,

//                    Phone =
//                        phone
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            ).ToList();
//        }

//        public int InsertEmployee(
//            Employee employee)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Employee_Insert",
//                new
//                {
//                    Employee_Name =
//                        employee.EmployeeName,

//                    Email_ID =
//                        employee.EmailId,

//                    Phone =
//                        employee.Phone,

//                    DOB =
//                        employee.DOB,

//                    DOJ =
//                        employee.DOJ,

//                    Created_By =
//                        employee.CreatedBy
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }

//        public int UpdateEmployee(
//            Employee employee)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Employee_Update",
//                new
//                {
//                    Employee_ID =
//                        employee.EmployeeId,

//                    Employee_Name =
//                        employee.EmployeeName,

//                    Email_ID =
//                        employee.EmailId,

//                    Phone =
//                        employee.Phone,

//                    DOB =
//                        employee.DOB,

//                    DOJ =
//                        employee.DOJ,

//                    Last_Modified_By =
//                        employee.LastModifiedBy
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }

//        public int DeleteEmployee(
//            int employeeId,
//            int modifiedBy)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Employee_Delete",
//                new
//                {
//                    Employee_ID =
//                        employeeId,

//                    Last_Modified_By =
//                        modifiedBy
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }
//    }
//}

