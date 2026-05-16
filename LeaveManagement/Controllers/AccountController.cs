using LeaveManagement.core.Interfaces;
using LeaveManagement.core.Models;

using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILoginService _service;

        private readonly IJwtService _jwtService;

        public AccountController(
            ILoginService service,
            IJwtService jwtService)
        {
            _service = service;
            _jwtService = jwtService;
        }

        // ================= LOGIN GET =================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ================= LOGIN POST =================

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _service.Login(model);

            if (user == null)
            {
                ViewBag.Message =
                    "Invalid Username or Password";

                return View(model);
            }

            // SESSION

            HttpContext.Session.SetInt32(
                "EmployeeId",
                user.EmployeeId
            );

            HttpContext.Session.SetInt32(
                "RoleId",
                user.RoleId
            );

            // JWT TOKEN

            string token =
                _jwtService.GenerateToken(user);

            HttpContext.Session.SetString(
                "JWToken",
                token
            );

            // DASHBOARD

            return RedirectToAction(
                "Index",
                "Dashboard"
            );
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(
                "Login",
                "Account"
            );
        }
    }
}