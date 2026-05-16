using Dapper;
using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;
using LeaveManagement.Utilities.Helper;
using System.Data;

namespace LeaveManagement.core.Services
{
    public class LeaveBalanceRepository : ILeaveBalanceRepository
    {
        private readonly DbHelper _dbHelper;

        public LeaveBalanceRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<LeaveBalanceModel> GetLeaveBalance(
            int employeeId,
            int roleId
        )
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Query<LeaveBalanceModel>(
                "sp_GetLeaveBalance",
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