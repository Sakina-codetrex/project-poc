using CDTR.Common;
using CDTR.Interface.Service;
using CDTR.Models;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CDTR.Web.AccountCore.Controllers
{
    public class LocationController : Controller
    {
        private readonly ILocationServices _loctionService;
        private readonly ILogger<LocationController> _logger;
        public LocationController(ILocationServices locationServices, ILogger<LocationController> logger)
        {
            _loctionService = locationServices;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? countryId, int? stateId, int? cityId)
        {
            LocationResponse response = new LocationResponse();
            try
            {
                response.SelectedCountryId = countryId;
                response.SelectedStateId = stateId;
                response.SelectedCityId = cityId;

                var countryResponse = await _loctionService.GetCountry();
                var stateResponse = await _loctionService.GetState(countryId);
                var cityResponse = await _loctionService.GetCity(stateId);

                _logger.LogInformation(JsonConvert.SerializeObject(stateResponse));
                response.Countries = countryResponse.data;
                response.States = stateResponse.data;
                response.Cities = cityResponse.data;
                return View(response);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Vendor");
                TempData["ErrorMessage"] = "An error occurred while show all Customer.";
                return View(response);
            }
        }

        [HttpPost]
        public async Task <IActionResult> Index(LocationResponse data)
        {
            return RedirectToAction("Index", new { countryId = data.SelectedCountryId, stateId = data.SelectedStateId, cityId = data.SelectedCityId });
        }

        [HttpGet]
        public async Task<IActionResult> AjaxDropDown()
        {
            LocationResponse response = new LocationResponse();
            try
            {  

                var countryResponse = await _loctionService.GetCountry(); 
                _logger.LogInformation(JsonConvert.SerializeObject(countryResponse));
                response.Countries = countryResponse.data; 
                return View(response);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to show all Vendor");
                TempData["ErrorMessage"] = "An error occurred while show all Customer.";
                return View(response);
            }
        }
        public async Task<JsonResult> GetStateByCountry(int countryId)
        {
            try
            {
                var response = await _loctionService.GetState(countryId);
                if (response.statusCode == Constants.SuccessCode)
                {
                    var states = response.data as IEnumerable<StateResponse>;


                    return Json(new
                    {
                        errorCode = response.statusCode,
                        errorMessage = response.message,
                        states = states.Select(s => new
                        {
                            Value = s.StateId.ToString(),
                            Text = s.StateName
                        })
                    });
                }
                else
                {
                    return Json(new { errorCode = response.statusCode, errorMessage = response.message, states = "" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetAllCitiesByStateID : {ex.Message}");
                return Json(new { errorCode = Constants.ExceptionCode, errorMessage = ex.Message, states = "" });
            }
        }

        public async Task<JsonResult> GetCityByState(int stateId)
        {
            try
            {
                var response = await _loctionService.GetCity(stateId);
                if (response.statusCode == Constants.SuccessCode)
                {
                    var cities = response.data as IEnumerable<CityResponse>;


                    return Json(new
                    {
                        errorCode = response.statusCode,
                        errorMessage = response.message,
                        cities = cities.Select(c => new
                        {
                            Value = c.CityId.ToString(),
                            Text = c.CityName
                        })
                    });
                }
                else
                {
                    return Json(new { errorCode = response.statusCode, errorMessage = response.message, cities = "" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetAllCitiesByStateID : {ex.Message}");
                return Json(new { errorCode = Constants.ExceptionCode, errorMessage = ex.Message, cities = "" });
            }
        }

    }   
}    

