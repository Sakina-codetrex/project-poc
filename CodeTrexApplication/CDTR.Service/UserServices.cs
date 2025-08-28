using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Interface.Service;
using CDTR.Models;
using CDTR.Repository;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Service
{
    public class UserServices  : IUserServices
    {
        private readonly ILogger<UserServices> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;
        private readonly string? env;
        public UserServices(IConfiguration configuration, IUserRepository userRepository, ILogger<UserServices> logger) 
        {
            _config = configuration;
            _userRepository = userRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];
        }

        public async Task<Response> EditUser(UserRequest userRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<Response> GetAllUser()
        {
            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _userRepository.GetAllUser(); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All Users are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all Users");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterUser(UserRequest userRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<Response> RemoveUser(int id)
        {
            Response response = new Response();
            try
            {
                response = await _userRepository.RemoveUser(id);
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("User is deleted");
                }
                else
                {
                    _logger.LogInformation("Failed to Usre Delete");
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
