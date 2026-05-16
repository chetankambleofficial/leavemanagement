using Dapper;

using LeaveManagement.core.Models;
using LeaveManagement.data.Interfaces;
using LeaveManagement.Utilities.Helper;

using System.Data;

namespace LeaveManagement.data.Repositories
{
    public class LoginRepository : ILoginRepository
    {
        private readonly DbHelper _dbHelper;

        public LoginRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public LoginModel ValidateUser(LoginModel model)
        {
            using IDbConnection db = _dbHelper.Connection;

            return db.QueryFirstOrDefault<LoginModel>(
                "SP_ValidateUser",
                new
                {
                    model.Username,
                    model.Password
                },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}