using LeaveManagement.core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class LeaveBalanceController : Controller
    {
        private readonly ILeaveBalanceService _service;

        public LeaveBalanceController(ILeaveBalanceService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var employeeId = HttpContext.Session.GetInt32("EmployeeId");
            var roleId = HttpContext.Session.GetInt32("RoleId");

            if (employeeId == null || roleId == null)
            {
                return RedirectToAction("Index", "Account");
            }

            var data = _service.GetLeaveBalance(
                employeeId.Value,
                roleId.Value
            );

            return View(data);
        }
    }
}