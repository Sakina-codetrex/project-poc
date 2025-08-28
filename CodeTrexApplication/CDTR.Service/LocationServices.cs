using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Interface.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Service
{
    public class LocationServices : ILocationServices
    {

        private readonly ILogger<ILocationServices> _logger;
        private readonly ILocationRepository _locationRepository;
        private readonly IConfiguration _config;
        private readonly string? env;
        public LocationServices(IConfiguration configuration, ILocationRepository locationRepository, ILogger<LocationServices> logger)
        {
            _config = configuration;
            _locationRepository = locationRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];
        }

        public async Task<Response> GetCity(int? stateId)
        {


            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _locationRepository.GetCity(stateId); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All City are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all City");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }
        public async Task<Response> GetCountry()
        {


            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _locationRepository.GetCountry(); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All Country are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all Country");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> GetState(int? countryId)
        {


            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _locationRepository.GetState(countryId); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All State are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all State");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }
    }
}
