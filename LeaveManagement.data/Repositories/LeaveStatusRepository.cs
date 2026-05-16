using Dapper;
using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;
using LeaveManagement.Utilities.Helper;
using System.Data;

namespace LeaveManagement.core.Services
{
    public class LeaveStatusRepository
        : ILeaveStatusRepository
    {
        private readonly DbHelper _dbHelper;

        public LeaveStatusRepository(
            DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<LeaveStatusModel> GetLeaveStatus(
            int employeeId,
            int roleId)
        {
            using IDbConnection db =
                _dbHelper.Connection;

            return db.Query<LeaveStatusModel>(
                "sp_GetLeaveStatus",
                new
                {
                    EmployeeId = employeeId,
                    RoleId = roleId
                },
                commandType: CommandType.StoredProcedure
            ).ToList();
        }
    }
}