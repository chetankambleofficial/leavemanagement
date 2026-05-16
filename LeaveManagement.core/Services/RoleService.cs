//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace LeaveManagement.core.Services
//{
//    public class RoleService:IRoleService
//    {
//        private readonly IRoleRepository _roleRepository;

//        public RoleService(IRoleRepository roleRepository)
//        {
//            _roleRepository = roleRepository;
//        }

//        public List<RoleModel>GetAllRoles()
//        {
//            return _roleRepository.GetAllRoles();
//        }
//        public int InsertRole(RoleModel role)
//        {
//            return _roleRepository.InsertRole(role);
//        }
//        public int UpdateRole(RoleModel role)
//        {
//            throw new NotImplementedException();
//        }
//        public int DeleteRole(int  roleId,int modifiedBy)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
