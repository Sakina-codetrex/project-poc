using CDTR.Common;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection.Metadata;

namespace CDTR.Web.AccountCore.Controllers
{
    public class SchoolController : Controller
    {
        private readonly ISchoolServices _schoolServices;
        private readonly ILogger<SchoolController> _logger;


        public SchoolController(ISchoolServices schoolServices, ILogger<SchoolController> logger )
        {
            _schoolServices = schoolServices;
            _logger = logger;
        }

        public async Task <IActionResult> Index()
        {
            List<SchoolResponse> schools  = new List<SchoolResponse>();
            try
            {

                var reponse = await _schoolServices.GetAllSchool();

                _logger.LogInformation(JsonConvert.SerializeObject(reponse));
                if (reponse.statusCode == Constants.SuccessCode)
                {
                    schools = reponse.data;

                }
                return View(schools);

            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Failed to show  all school details ");
                TempData["Error Message"] = "An error occured  while  show  all school detalis .";
                return View(schools); 
            }
        }
        [HttpPost]
        public async Task<IActionResult> HandleSchool(int id, string actionType)
        {
            if (actionType == "Edit")
            {
                _logger.LogInformation("Redirecting to EditUser action with ID: {Id}", id);
                return RedirectToAction("EditUser", "User", new { id });
            }
            else if (actionType == "Delete")
            {
                try
                {
                    _logger.LogInformation("Attempting to delete user with ID: {Id}", id);
                    var response = await _schoolServices.RemoveSchool(id);

                    if (response.statusCode == 200)
                    {
                        TempData["id"] = response.data.ToString();
                        return RedirectToAction("Index", "Vendor");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to delete user.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting user with ID: {Id}", id);
                    TempData["ErrorMessage"] = "An error occurred while deleting the user.";
                }
            }
            return RedirectToAction("Index", "School");
        }
        [HttpGet]
        public async Task<IActionResult> Registration()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registration(SchoolRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return RedirectToAction("Registration", "School");
                }
                _logger.LogInformation(JsonConvert.SerializeObject(request));

                var response = await _schoolServices.RegisterSchool(request);

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == 200)
                {

                    TempData["id"] = response.data.ToString();
                    return RedirectToAction("Index", "School");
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
            return RedirectToAction("Index", "School");
        }
    }
}
 