using LeaveManagement.Core.Interfaces;
using LeaveManagement.Core.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace LeaveManagement.Controllers
{
    public class EmpManagementController : Controller
    {
        private readonly IEmpManagementService _service;

        public EmpManagementController(IEmpManagementService service)
        {
            _service = service;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            return View();
        }

        // ================= GRID =================
        [HttpGet]
        public IActionResult GetEmployees()
        {
            var data = _service.GetEmployees();

            return Json(data ?? new List<EmployeeManagement>());
        }

        // ================= CREATE GET =================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = _service.GetRoles();
            ViewBag.Designations = _service.GetDesignations();
            ViewBag.Managers = _service.GetManagers();

            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        public IActionResult Create(EmployeeManagement model)
        {
            ModelState.Remove("Created_By");
            ModelState.Remove("Role_Name");
            ModelState.Remove("Designation_Name");
            ModelState.Remove("Reporting_Manager");

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _service.GetRoles();
                ViewBag.Designations = _service.GetDesignations();
                ViewBag.Managers = _service.GetManagers();
                return View(model);
            }

            model.Created_By = 1;

            _service.AddEmployee(model);

            TempData["Message"] = "Employee Added Successfully";
            return RedirectToAction("Index");
        }

        // ================= EDIT GET =================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _service.GetEmployeeById(id);

            if (model == null)
                return NotFound();

            ViewBag.Roles = _service.GetRoles();
            ViewBag.Designations = _service.GetDesignations();
            ViewBag.Managers = _service.GetManagers();

            return View(model);
        }

        // ================= EDIT POST =================
        [HttpPost]
        public IActionResult Edit(EmployeeManagement model)
        {
            ModelState.Remove("Created_By");
            ModelState.Remove("Role_Name");
            ModelState.Remove("Designation_Name");
            ModelState.Remove("Reporting_Manager");
            ModelState.Remove("Password");

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _service.GetRoles();
                ViewBag.Designations = _service.GetDesignations();
                ViewBag.Managers = _service.GetManagers();
                return View(model);
            }

            _service.UpdateEmployee(model);

            TempData["Message"] = "Employee Updated Successfully";
            return RedirectToAction("Index");
        }
    }
}