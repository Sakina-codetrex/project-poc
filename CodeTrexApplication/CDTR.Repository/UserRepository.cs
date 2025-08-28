using Azure.Core;
using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using CDTR.Common;


namespace CDTR.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ILogger<UserRepository> _logger;
        private readonly IDapperContext _context;
        private string procedureName = string.Empty;
        public UserRepository(IDapperContext context, ILogger<UserRepository> logger) 
        {
            _context = context;
            _logger = logger;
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

                procedureName = Constants.GetAllUsersProc;


                var users = await _context.ExecuteStoredProcedureAsync<UserResponse>(procedureName, null); // Assuming no parameters are needed
                response.statusCode = users.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = users.Count() == 0 ? "Data not found" : "Success";
                response.data = users;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterUser(UserRequest userRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<Response> RemoveUser(int userId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.DeleteUsreProc;

                var parameters = new
                {
                    id = userId
                };
                response = await _context.ExecuteQueryFirstOrDefaultAsync<Response>(procedureName, parameters);
                if (response.statusCode == 0)
                {
                    response.statusCode = (int)HttpStatusCode.OK;
                }
                else if (response.statusCode == -1)
                {
                    response.statusCode = (int)HttpStatusCode.ExpectationFailed;
                }
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }
    }
}
