using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CDTR.Common;

namespace CDTR.Web.AccountCore.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _employeeService;
        private readonly ILogger<EmployeeController> _logger;
        public EmployeeController(IEmployeeServices employeeService, ILogger<EmployeeController> logger)
        {
            _employeeService = employeeService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            List<EmployeeResponse> users = new List<EmployeeResponse>();
            try
            {

                var response = await _employeeService.GetAllEmployee();

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == Constants.SuccessCode)
                {
                    users = response.data;
                }
                return View(users);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Employee");
                TempData["ErrorMessage"] = "An error occurred while show all Users.";
                return View(users);
            } 
        }
        [HttpPost]
        public async Task<IActionResult> HandleEmployee(int id, string actionType)
        {
            if (actionType == "Edit")
            {
                _logger.LogInformation("Redirecting to EditEmployee action with ID: {Id}", id);
                return RedirectToAction("EditEmployee", "Employee", new { id });
            }
            else if (actionType == "Delete")
            {
                try
                {
                    _logger.LogInformation("Attempting to delete employee with ID: {Id}", id);
                    var response = await _employeeService.RemoveEmployee(id);

                    if (response.statusCode == 200)
                    {
                        TempData["id"] = response.data.ToString();
                        return RedirectToAction("Index", "Employee");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to delete employee.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting vender with ID: {Id}", id);
                    TempData["ErrorMessage"] = "An error occurred while deleting the employee.";
                }
            }

            return RedirectToAction("Index", "Employee");
        }
        [HttpGet]
        public async Task<IActionResult> Registration()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registration(EmployeeRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return RedirectToAction("Registration", "Vendor");
                }
                _logger.LogInformation(JsonConvert.SerializeObject(request));

                var response = await _employeeService.RegisterEmployee(request);

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == 200)
                {

                    TempData["id"] = response.data.ToString();
                    return RedirectToAction("Index", "Employee");
                }
                else if (response.statusCode == 5 || response.statusCode == 4)
                {
                    ViewData["_ErrorMessage"] = response.errorMessage;
                }
                else
                {
                    ViewData["_ErrorMessage"] = response.message;
                }

            }
            catch (Exception ex)
            {
                ViewData["_ErrorMessage"] = ex.Message;
            }
            return RedirectToAction("Index", "Employee");
        }

    }
}
