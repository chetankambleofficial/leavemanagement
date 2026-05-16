using LeaveManagement.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class LeaveStatusController:Controller
    {
        private readonly ILeaveStatusService _service;
        public LeaveStatusController(ILeaveStatusService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            int employeeId = HttpContext.Session.GetInt32("EmployeeId") ?? 0;

            int roleId = HttpContext.Session.GetInt32("RoleId") ?? 0;

            var result = _service.GetLeaveStatus(employeeId, roleId);
            return View(result);
        }
    }
}
