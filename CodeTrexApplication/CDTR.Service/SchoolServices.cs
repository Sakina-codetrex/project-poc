using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Service
{
    public class SchoolServices : ISchoolServices
    {
        private readonly ILogger<SchoolServices> _logger;
        private readonly ISchoolRepository _schoolRepository;
        private readonly IConfiguration _config;
        private readonly string? env;

        public SchoolServices(IConfiguration configuration, ISchoolRepository schoolRepository, ILogger<SchoolServices> logger)
        {
            _config = configuration;
            _schoolRepository = schoolRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];

        }

        public async Task<Response> GetAllSchool()
        {
            Response response = new Response();

            try
            {
                //Call call repository method get to all  school
                response = await _schoolRepository.GetAllSchool();
                // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {
                    _logger.LogInformation("All School details are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load Sachool detalis");
                }

            }
            catch (Exception ex)
            { 
                response = new Response(Constants.ExceptionCode,null,null,null, env == "Producation" ? Constants.FailureMessage :ex.Message);
            
            }

            return response; 
        }

        public async Task<Response> RegisterSchool(SchoolRequest request)
        {
            Response response = new Response();
            try
            {
                response = await _schoolRepository.RegisterSchool(request);

                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Registration Succesful For School : {Username}", request.Name);
                }
                else
                {
                    _logger.LogInformation("Registration failed For School : {Username}", request.Name);
                }

            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RemoveSchool(int id)
        {
            Response response = new Response();
            try
            {
                response = await _schoolRepository.RemoveSchool(id);
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("User is deleted");
                }
                else
                {
                    _logger.LogInformation("Failed to delete User");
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

