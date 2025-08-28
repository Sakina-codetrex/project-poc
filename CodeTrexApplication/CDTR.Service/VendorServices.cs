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
    public class VendorServices : IVendorServices
    {
        private readonly ILogger<IVendorServices> _logger;
        private readonly IVendorRepository _vendorRepository;
        private readonly IConfiguration _config;
        private readonly string? env;
        public VendorServices(IConfiguration configuration, IVendorRepository vendorRepository, ILogger<VendorServices> logger)
        {
            _config = configuration;
            _vendorRepository = vendorRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];
        }

        public async Task<Response> GetAllVendor()
        {
          
        
            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _vendorRepository.GetAllVendor(); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All Vendor are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all Vendor");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        
        public async Task<Response> RegisterVendor(VendorRequest request)
        {
            Response response = new Response();
            try
            {
                response = await _vendorRepository.RegisterVendor(request);

                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Registration Succesful For User : {Username}", request.Name);
                }
                else
                {
                    _logger.LogInformation("Registration failed For User : {Username}", request.Name);
                }

            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RemoveVendor(int id)
        {
            Response response = new Response();
            try
            {
                response = await _vendorRepository.RemoveVendor(id);
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Vendor is deleted");
                }
                else
                {
                    _logger.LogInformation("Failed to delete Delete");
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

