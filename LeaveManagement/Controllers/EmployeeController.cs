//using LeaveManagement.core.Interfaces;
//using LeaveManagement.core.Models;
//using Microsoft.AspNetCore.Mvc;
//using System;

//namespace LeaveManagement.Controllers
//{
//    public class EmployeeController : Controller
//    {
//        private readonly IEmployeeService _employeeService;

//        public EmployeeController(
//            IEmployeeService employeeService)
//        {
//            _employeeService = employeeService;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }

//        public IActionResult Dashboard()
//        {
//            return View();
//        }

//        [HttpGet]
//        public JsonResult GetAllEmployees(
//            string? employeeName,
//            string? emailId,
//            string? phone)
//        {
//            try
//            {
//                var employees =
//                    _employeeService.GetAllEmployees(
//                        employeeName,
//                        emailId,
//                        phone);

//                return Json(employees);
//            }
//            catch (Exception ex)
//            {
//                return Json(new
//                {
//                    success = false,
//                    message = ex.Message
//                });
//            }
//        }

//        [HttpPost]
//        public JsonResult InsertEmployee(
//            Employee employee)
//        {
//            try
//            {
//                employee.CreatedBy = 1;
//                employee.CreatedDate = DateTime.Now;
//                employee.Active = true;

//                int result =
//                    _employeeService.InsertEmployee(employee);

//                return Json(new
//                {
//                    success = result > 0,
//                    message = result > 0
//                    ? "Employee inserted successfully"
//                    : "Insert failed"
//                });
//            }
//            catch (Exception ex)
//            {
//                return Json(new
//                {
//                    success = false,
//                    message = ex.Message
//                });
//            }
//        }

//        [HttpPost]
//        public JsonResult UpdateEmployee(
//            Employee employee)
//        {
//            try
//            {
//                employee.LastModifiedBy = 1;
//                employee.LastModifiedDate = DateTime.Now;

//                int result =
//                    _employeeService.UpdateEmployee(employee);

//                return Json(new
//                {
//                    success = result > 0,
//                    message = result > 0
//                    ? "Employee updated successfully"
//                    : "Update failed"
//                });
//            }
//            catch (Exception ex)
//            {
//                return Json(new
//                {
//                    success = false,
//                    message = ex.Message
//                });
//            }
//        }

//        [HttpPost]
//        public JsonResult DeleteEmployee(
//            int employeeId)
//        {
//            try
//            {
//                int result =
//                    _employeeService.DeleteEmployee(
//                        employeeId,
//                        1);

//                return Json(new
//                {
//                    success = result > 0,
//                    message = result > 0
//                    ? "Employee deleted successfully"
//                    : "Delete failed"
//                });
//            }
//            catch (Exception ex)
//            {
//                return Json(new
//                {
//                    success = false,
//                    message = ex.Message
//                });
//            }
//        }
//    }
//}