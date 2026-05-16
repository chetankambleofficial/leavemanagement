using Dapper;
using LeaveManagement.core.Models;
using LeaveManagement.Core.Interfaces;
using LeaveManagement.Core.Models;
using LeaveManagement.Utilities.Helper;
using System.Data;

namespace LeaveManagement.Core.Services
{
    public class ApproveLeaveRepository : IApproveLeaveRepository
    {
        private readonly DbHelper _dbHelper;

        public ApproveLeaveRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<ApproveLeaveModel> GetPendingLeaves()
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Query<ApproveLeaveModel>(
                @"SELECT 
                    Employee_Leave_Details_ID,
                    Employee_ID,
                    Leave_Type_ID,
                    From_Date,
                    To_Date,
                    No_Of_Days,
                    IsApproved,
                    IsRejected
                  FROM Employee_Leave_Details
                  WHERE IsApproved = 0 
                  AND IsRejected = 0"
            ).ToList();
        }

        public int ApproveLeave(int leaveId, int userId, int roleId)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Execute(
                "sp_ApproveLeave",
                new
                {
                    LeaveId = leaveId,
                    UserId = userId,
                    RoleId = roleId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public int RejectLeave(int leaveId, int userId, int roleId)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.Execute(
                "sp_RejectLeave",
                new
                {
                    LeaveId = leaveId,
                    UserId = userId,
                    RoleId = roleId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        // IMPORTANT: You MUST implement this if interface requires it
        public LeaveBalanceModel GetLeaveBalance(int employeeId)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.QueryFirstOrDefault<LeaveBalanceModel>(
                "sp_GetLeaveBalance",
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}