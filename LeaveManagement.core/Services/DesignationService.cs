//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace LeaveManagement.core.Services
//{
//    public class DesignationService:IDesignationService
//    {
//        private readonly IDesignationRepository _designationRepository;

//        public DesignationService(IDesignationRepository designationRepository)
//        {
//            _designationRepository = designationRepository;
//        }

//        public List<DesignationModel> GetAllDesignations()
//        {
//            return _designationRepository.GetAllDesignations();

//        }
//        public int InsertDesignation(DesignationModel designation)
//        {
//            return _designationRepository.InsertDesignation(designation);
//        }
//        public int UpdateDesignation(DesignationModel designation)
//        {
//            throw new NotImplementedException();
//        }

//        public int DeleteDesignation(int Designation_Id, int modifiedBy)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
