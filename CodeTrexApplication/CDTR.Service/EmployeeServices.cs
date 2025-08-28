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
    public class EmployeeServices : IEmployeeServices
    {
        private readonly ILogger<EmployeeServices> _logger;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IConfiguration _config;
        private readonly string? env;
        public EmployeeServices(IConfiguration configuration, IEmployeeRepository employeeRepository, ILogger<EmployeeServices> logger)
        {
            _config = configuration;
            _employeeRepository = employeeRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];
        }

        public async Task<Response> GetAllEmployee()
        {
            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _employeeRepository.GetAllEmployee(); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All Employee are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all Employee");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterEmployee(EmployeeRequest request)
        {
            Response response = new Response();
            try
            {
                response = await _employeeRepository.RegisterEmployee(request);

                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Registration Succesful For Employee : {Username}", request.Name);
                }
                else
                {
                    _logger.LogInformation("Registration failed For Employee : {Username}", request.Name);
                }

            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RemoveEmployee(int id)
        {
            Response response = new Response();
            try
            {
                response = await _employeeRepository.RemoveEmployee(id);
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Employee is deleted");
                }
                else
                {
                    _logger.LogInformation("Failed to Employee Delete");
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
