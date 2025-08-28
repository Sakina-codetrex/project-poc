using CDTR.Common;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CDTR.Web.AccountCore.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentServices _studentService;
        private readonly ILogger<StudentController> _logger;
        public StudentController(IStudentServices studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            List<StudentResponse> users = new List<StudentResponse>();
            try
            {

                var response = await _studentService.GetAllStudent();

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == Constants.SuccessCode)
                {
                    users = response.data;
                }
                return View(users);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Student");
                TempData["ErrorMessage"] = "An error occurred while show all Student.";
                return View(users);
            }
        }

        [HttpPost]
        public async Task<IActionResult> HandleStudent(int id, string actionType)
        {
            if (actionType == "Edit")
            {
                _logger.LogInformation("Redirecting to EditStudent action with ID: {Id}", id);
                return RedirectToAction("EditStudent", "Student", new { id });
            }
            else if (actionType == "Delete")
            {
                try
                {
                    _logger.LogInformation("Attempting to delete student with ID: {Id}", id);
                    var response = await _studentService.RemoveStudent(id);

                    if (response.statusCode == 200)
                    {
                        TempData["id"] = response.data.ToString();
                        return RedirectToAction("Index", "Student");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to delete student.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting vender with ID: {Id}", id);
                    TempData["ErrorMessage"] = "An error occurred while deleting the student.";
                }
            }
            return RedirectToAction("Index", "Student");
        }
        [HttpGet]

        public async Task<IActionResult> Registration()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registration(StudentRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return RedirectToAction("Registration", "Student");
                }
                _logger.LogInformation(JsonConvert.SerializeObject(request));

                var response = await _studentService.RegisterStudent(request);

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == 200)
                {

                    TempData["id"] = response.data.ToString();
                    return RedirectToAction("Index", "Student");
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
            return RedirectToAction("Index", "Student");
        }

    }
}
