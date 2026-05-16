using LeaveManagement.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class ApproveLeaveController : Controller
    {
        private readonly IApproveLeaveService _service;

        public ApproveLeaveController(IApproveLeaveService service)
        {
            _service = service;
        }

        // GET: Pending Leaves
        public IActionResult Index()
        {
            var data = _service.GetPendingLeaves();
            return View(data);
        }

        // APPROVE
        [HttpPost]
        public IActionResult Approve(int leaveId)
        {
            int? userId = HttpContext.Session.GetInt32("EmployeeId");
            int? roleId = HttpContext.Session.GetInt32("RoleId");

            if (userId == null || roleId == null)
            {
                TempData["Message"] = "Session expired. Please login again.";
                return RedirectToAction("Index");
            }

            try
            {
                _service.ApproveLeave(leaveId, userId.Value, roleId.Value);
                TempData["Message"] = "Leave Approved Successfully";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        // REJECT
        [HttpPost]
        public IActionResult Reject(int leaveId)
        {
            int? userId = HttpContext.Session.GetInt32("EmployeeId");
            int? roleId = HttpContext.Session.GetInt32("RoleId");

            if (userId == null || roleId == null)
            {
                TempData["Message"] = "Session expired. Please login again.";
                return RedirectToAction("Index");
            }

            try
            {
                _service.RejectLeave(leaveId, userId.Value, roleId.Value);
                TempData["Message"] = "Leave Rejected Successfully";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}