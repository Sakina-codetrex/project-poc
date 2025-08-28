using CDTR.Common;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CDTR.Web.AccountCore.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerServices _customerService;
        private readonly ILogger<CustomerController> _logger;
        public CustomerController(ICustomerServices customerService, ILogger<CustomerController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        
        public async Task <IActionResult> Index()
        {
            List<CustomerResponse> users = new List<CustomerResponse>();
            try
            {

                var response = await _customerService.GetAllCustomer();

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == Constants.SuccessCode)
                {
                    users = response.data;
                }
                return View(users);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Customer");
                TempData["ErrorMessage"] = "An error occurred while show all Customer.";
                return View(users);
            }
        }
        [HttpPost]
        public async Task<IActionResult> HandleCustomer(int id, string actionType)
        {
            if (actionType == "Edit")
            {
                _logger.LogInformation("Redirecting to EditCustomer action with ID: {Id}", id);
                return RedirectToAction("EditCustomer", "Customer", new { id });
            }
            else if (actionType == "Delete")
            {
                try
                {
                    _logger.LogInformation("Attempting to delete Customer with ID: {Id}", id);
                    var response = await _customerService.RemoveCustomer(id);

                    if (response.statusCode == 200)
                    {
                        TempData["id"] = response.data.ToString();
                        return RedirectToAction("Index", "Customer");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Failed to delete customer.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting customer with ID: {Id}", id);
                    TempData["ErrorMessage"] = "An error occurred while deleting the customer.";
                }
            }

            return RedirectToAction("Index", "Customer");
        }

        public async Task<IActionResult> Registration()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registration(CustomerRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return RedirectToAction("Registration", "Customer");
                }
                _logger.LogInformation(JsonConvert.SerializeObject(request));

                var response = await _customerService.RegisterCustomer(request);

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == 200)
                {

                    TempData["id"] = response.data.ToString();
                    return RedirectToAction("Index", "Customer");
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
            return RedirectToAction("Index", "Customer");
        }
    }

    
}
