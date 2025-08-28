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

namespace CDTR.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ILogger<EmployeeRepository> _logger;
        private readonly IDapperContext _context;
        private string procedureName = string.Empty;
        public EmployeeRepository(IDapperContext context, ILogger<EmployeeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Response> GetAllEmployee()
        {
            Response response = new Response();
            try
            {

                procedureName = Constants.GetAllEmployeeProc;


                var employees = await _context.ExecuteStoredProcedureAsync<EmployeeResponse>(procedureName, null); // Assuming no parameters are needed
                response.statusCode = employees.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = employees.Count() == 0 ? "Data not found" : "Success";
                response.data = employees;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterEmployee(EmployeeRequest request)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.RegisterEmployeeProc;
                var parameters = new
                {
                    name = request.Name,
                    Email = request.Email,
                    Age = request.Age,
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

        public async Task<Response> RemoveEmployee(int employeeId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.DeleteEmployeeProc;

                var parameters = new
                {
                    id = employeeId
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
