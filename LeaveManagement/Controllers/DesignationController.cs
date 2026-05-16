//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using Microsoft.AspNetCore.Mvc;

//namespace LeaveManagement.web.Controllers
//{
//    public class DesignationController : Controller
//    {
//        private readonly IDesignationService _designationService;

//        public DesignationController(IDesignationService designationService)
//        {
//            _designationService = designationService;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }

//        [HttpGet]
//        public JsonResult GetAllDesignations()
//        {
//            var data = _designationService.GetAllDesignations();

//            return Json(data);
//        }

//        [HttpPost]
//        public JsonResult InsertDesignation(DesignationModel designation)
//        {
//            int result = _designationService.InsertDesignation(designation);

//            return Json(result);
//        }
//    }
//}