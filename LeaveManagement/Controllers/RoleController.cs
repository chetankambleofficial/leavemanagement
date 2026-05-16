//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using Microsoft.AspNetCore.Mvc;

//namespace LeaveManagement.Controllers
//{
//    public class RoleController:Controller
//    {
//        private readonly IRoleService _roleService;
        
//        public RoleController(IRoleService roleService)
//        {
//            _roleService = roleService;

//        }
//        public IActionResult Index()
//        {
//            return View();
//        }

//        [HttpGet]
//        public JsonResult GetAllRoles()
//        {
//            var roles = _roleService.GetAllRoles();

//            return Json(roles);
//        }

//        [HttpPost]
//        public JsonResult InsertRole(RoleModel role)
//        {
//            int result = _roleService.InsertRole(role);

//            return Json(result);
//        }
//    }
//}
