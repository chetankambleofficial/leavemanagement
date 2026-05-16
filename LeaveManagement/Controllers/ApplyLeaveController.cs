using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class ApplyLeaveController : Controller
    {
        private readonly IApplyLeaveService _service;

        public ApplyLeaveController(IApplyLeaveService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Apply(ApplyLeave leave)
        {
            try
            {
                var empId = HttpContext.Session.GetInt32("EmployeeId");

                if (empId == null)
                {
                    return RedirectToAction("Index", "Account");
                }

                leave.EmployeeId = empId.Value;
                leave.CreatedBy = empId.Value;

                _service.ApplyLeave(leave);

                TempData["Message"] = "Leave Applied Successfully";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}