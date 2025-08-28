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
    public class StudentServices : IStudentServices
    {
        private readonly ILogger<StudentServices> _logger;
        private readonly IStudentRepository _studentRepository;
        private readonly IConfiguration _config;
        private readonly string? env;
        public StudentServices(IConfiguration configuration, IStudentRepository studentRepository, ILogger<StudentServices> logger)
        {
            _config = configuration;
            _studentRepository = studentRepository;
            _logger = logger;
            env = _config["ASPNETCORE_ENVIRONMENT"];    
        }

        public async Task<Response> GetAllStudent()
        {
            Response response = new Response();
            try
            {
                // Call the repository method to get all users
                response = await _studentRepository.GetAllStudent(); // Assuming this method exists in your repository
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("All Student are here");
                }
                else
                {
                    _logger.LogInformation("Failed to load all Student");
                }
            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterStudent(StudentRequest request)
        {
            Response response = new Response();
            try
            {
                response = await _studentRepository.RegisterStudent(request);

                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Registration Succesful For Student : {Username}", request.Name);
                }
                else
                {
                    _logger.LogInformation("Registration failed For Student : {Username}", request.Name);
                }

            }
            catch (Exception ex)
            {
                response = new Response(Constants.ExceptionCode, null, null, null, env == "Production" ? Constants.FailureMessage : ex.Message);
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public Task RegisterStudent(VendorRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<Response> RemoveStudent(int id)
        {
            Response response = new Response();
            try
            {
                response = await _studentRepository.RemoveStudent(id);
                if (response.statusCode == Constants.SuccessCode)
                {

                    _logger.LogInformation("Student is deleted");
                }
                else
                {
                    _logger.LogInformation("Failed to Student Delete");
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
