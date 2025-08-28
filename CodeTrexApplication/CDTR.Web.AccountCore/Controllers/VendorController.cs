using CDTR.Common;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CDTR.Web.AccountCore.Controllers
{
    public class VendorController : Controller
    {
        private readonly IVendorServices _vendorService;
        private readonly ILogger<VendorController> _logger;
        public VendorController(IVendorServices vendorService, ILogger<VendorController> logger)
        {
            _vendorService = vendorService;
            _logger = logger;
        }


        public async Task <IActionResult> Index()
        {
            List<VendorResponse> users = new List<VendorResponse>();
            try
            {

                var response = await _vendorService.GetAllVendor();

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == Constants.SuccessCode)
                {
                    users = response.data;
                }
                return View(users);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Vendor");
                TempData["ErrorMessage"] = "An error occurred while show all Customer.";
                return View(users);
            }
        }
        [HttpPost]
        public async Task<IActionResult> HandleVendor(int id, string actionType)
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
                    var response = await _vendorService.RemoveVendor(id);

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

            return RedirectToAction("Index", "Vendor");
        }
        [HttpGet]
        public async Task<IActionResult> Registration()
        {
                return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registration(VendorRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return RedirectToAction("Registration", "Vendor");
                }
                _logger.LogInformation(JsonConvert.SerializeObject(request));

                var response = await _vendorService.RegisterVendor(request);

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == 200)
                {

                    TempData["id"] = response.data.ToString();
                    return RedirectToAction("Index", "Vendor");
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
            return RedirectToAction("Index", "Vendor");
        }

    }

}

