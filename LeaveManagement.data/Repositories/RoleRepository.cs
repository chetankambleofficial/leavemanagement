//using Dapper;
//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using LeaveManagement.Utilities.Helper;
//using System.Data;

//namespace LeaveManagement.core.Services
//{
//    public class RoleRepository : IRoleRepository
//    {
//        private readonly DbHelper _dbHelper;

//        public RoleRepository(
//            DbHelper dbHelper)
//        {
//            _dbHelper = dbHelper;
//        }

//        public List<RoleModel> GetAllRoles()
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Query<RoleModel>(
//                "SP_Role_GetAll",
//                commandType:
//                    CommandType.StoredProcedure
//            ).ToList();
//        }

//        public int InsertRole(
//            RoleModel role)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Role_Insert",
//                new
//                {
//                    Role_Name =
//                        role.RoleName,

//                    Created_By = 1
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }

//        public int UpdateRole(
//            RoleModel role)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Role_Update",
//                new
//                {
//                    Role_ID =
//                        role.RoleId,

//                    Role_Name =
//                        role.RoleName,

//                    Last_Modified_By = 1
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }

//        public int DeleteRole(
//            int roleId,
//            int modifiedBy)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Role_Delete",
//                new
//                {
//                    Role_ID =
//                        roleId,

//                    Last_Modified_By =
//                        modifiedBy
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }
//    }
//}