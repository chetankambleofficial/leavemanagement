//using Dapper;
//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using LeaveManagement.Utilities.Helper;
//using System.Data;

//namespace LeaveManagement.data.Repositories
//{
//    public class DesignationRepository : IDesignationRepository
//    {
//        private readonly DbHelper _dbHelper;

//        public DesignationRepository(
//            DbHelper dbHelper)
//        {
//            _dbHelper = dbHelper;
//        }

//        public List<DesignationModel> GetAllDesignations()
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Query<DesignationModel>(
//                "SP_Designation_GetAll",
//                commandType:
//                    CommandType.StoredProcedure
//            ).ToList();
//        }

//        public int InsertDesignation(
//            DesignationModel designation)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Designation_Insert",
//                new
//                {
//                    Designation_Name =
//                        designation.DesignationName,

//                    Designation_Short_Name =
//                        designation.DesignationShortName,

//                    Created_By = 1
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }

//        public int UpdateDesignation(
//            DesignationModel designation)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Designation_Update",
//                new
//                {
//                    Designation_ID =
//                        designation.DesignationId,

//                    Designation_Name =
//                        designation.DesignationName,

//                    Last_Modified_By = 1
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }

//        public int DeleteDesignation(
//            int designationId,
//            int modifiedBy)
//        {
//            using IDbConnection db =
//                _dbHelper.Connection;

//            return db.Execute(
//                "SP_Designation_Delete",
//                new
//                {
//                    Designation_ID =
//                        designationId,

//                    Last_Modified_By =
//                        modifiedBy
//                },
//                commandType:
//                    CommandType.StoredProcedure
//            );
//        }
//    }
//}