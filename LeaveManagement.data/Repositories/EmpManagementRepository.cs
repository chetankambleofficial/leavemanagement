using Dapper;
using LeaveManagement.Core.Interfaces;
using LeaveManagement.Core.Models;
using LeaveManagement.Utilities.Helper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LeaveManagement.Core.Services
{
    public class EmpManagementRepository : IEmpManagementRepository
    {
        private readonly DbHelper _dbHelper;

        public EmpManagementRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<EmployeeManagement> GetEmployees()
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Query<EmployeeManagement>(
                "sp_GetEmployees",
                commandType: CommandType.StoredProcedure
            ).ToList();
        }

        public EmployeeManagement GetEmployeeById(int id)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.QueryFirstOrDefault<EmployeeManagement>(
                "sp_GetEmployeeById",
                new { Employee_ID = id },
                commandType: CommandType.StoredProcedure
            );
        }

        public int AddEmployee(EmployeeManagement model)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.QuerySingle<int>(
                "sp_AddEmployee",
                new
                {
                    model.Employee_Name,
                    model.Email_ID,
                    model.Phone,
                    model.DOB,
                    model.DOJ,
                    model.Username,
                    model.Password,
                    model.Role_ID,
                    model.Designation_ID,
                    model.Reporting_To,
                    model.Created_By
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public int UpdateEmployee(EmployeeManagement model)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Execute(
                "sp_UpdateEmployee",
                new
                {
                    model.Employee_ID,
                    model.Employee_Name,
                    model.Email_ID,
                    model.Phone,
                    model.DOB,
                    model.DOJ,
                    model.Role_ID,
                    model.Designation_ID,
                    model.Reporting_To
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public List<Roles> GetRoles()
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Query<Roles>(
                "sp_GetRoles",
                commandType: CommandType.StoredProcedure
            ).ToList();
        }

        public List<Designation> GetDesignations()
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Query<Designation>(
                "sp_GetDesignations",
                commandType: CommandType.StoredProcedure
            ).ToList();
        }

        public List<EmployeeManagement> GetManagers()
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Query<EmployeeManagement>(
                "sp_GetManagers",
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
    }
}