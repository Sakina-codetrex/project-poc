using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CDTR.Service
{
    public class CustomerServices : ICustomerServices
    {
        private readonly ILogger<CustomerServices> _logger;
        private readonly ICustomerRepository _customerRepository;
        private readonly IConfiguration _config;
        private readonly string? env;
        public CustomerServices(IConfiguration configuration, ICustomerRepository customerRepository, ILogger<CustomerServices> logger)
        {
            _config = configuration;
            _customerRepository = customerRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];
        }
        public async Task<Response> GetAllCustomer()
        {
            Response response = new Response();
            try
            {
                // Call the repository method to get all Customer.
                response = await _customerRepository.GetAllCustomer(); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All Customer are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all Customer");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterCustomer(CustomerRequest request)
        {
            Response response = new Response();
            try
            {
                response = await _customerRepository.RegisterCustomer(request);

                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Registration Succesful For Customer : {Username}", request.Name);
                }
                else
                {
                    _logger.LogInformation("Registration failed For Customer : {Username}", request.Name);
                }

            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RemoveCustomer(int id)
        {
            Response response = new Response();
            try
            {
                response = await _customerRepository.RemoveCustomer(id);
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Customer is deleted");
                }
                else
                {
                    _logger.LogInformation("Failed to Customer Delete");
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