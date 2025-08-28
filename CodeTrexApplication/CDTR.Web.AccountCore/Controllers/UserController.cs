using CDTR.Common;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CDTR.Web.AccountCore.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserServices _userService;
        private readonly ILogger<UserController> _logger;
        public UserController(IUserServices userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }




        public async Task<IActionResult> Index()
        {
            List<UserResponse> users = new List<UserResponse>();
            try
            {

                var response = await _userService.GetAllUser();

                _logger.LogInformation(JsonConvert.SerializeObject(response));
                if (response.statusCode == Constants.SuccessCode)
                {
                    users = response.data;
                }
                return View(users);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Users");
                TempData["ErrorMessage"] = "An error occurred while show all Users.";
                return View(users);
            }

        }
        [HttpPost]
        public async Task<IActionResult> HandleUser(int id, string actionType)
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
                    var response = await _userService.RemoveUser(id);

                    if (response.statusCode == 200)
                    {
                        TempData["id"] = response.data.ToString();
                        return RedirectToAction("Index", "User");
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

            return RedirectToAction("Index", "User");
        }




    }     
}
