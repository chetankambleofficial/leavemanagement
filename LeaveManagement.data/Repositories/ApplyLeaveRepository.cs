using Dapper;
using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;
using LeaveManagement.Utilities.Helper;
using System.Data;

namespace LeaveManagement.core.Services
{
    public class ApplyLeaveRepository : IApplyLeaveRepository
    {
        private readonly DbHelper _dbHelper;

        public ApplyLeaveRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public int ApplyLeave(ApplyLeave leave)
        {
            using IDbConnection db = _dbHelper.Connection;

            var result = db.Execute(
                "SP_Apply_Leave",
                new
                {
                    Employee_ID = leave.EmployeeId,
                    Leave_Type_ID = leave.LeaveTypeId,
                    From_Date = leave.FromDate,
                    To_Date = leave.ToDate,
              
                    Created_By = leave.CreatedBy
                },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
    }
}