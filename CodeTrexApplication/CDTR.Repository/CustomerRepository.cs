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
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ILogger<CustomerRepository> _logger;
        private readonly IDapperContext _context;
        private string procedureName = string.Empty;
        public CustomerRepository(IDapperContext context, ILogger<CustomerRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Response> GetAllCustomer()
        {
            Response response = new Response();
            try
            {

                procedureName = Constants.GetAllCustomerProc;


                var customers = await _context.ExecuteStoredProcedureAsync<CustomerResponse>(procedureName, null); // Assuming no parameters are needed
                response.statusCode = customers.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = customers.Count() == 0 ? "Data not found" : "Success";
                response.data = customers;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterCustomer(CustomerRequest request)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.RegisterCustomerProc;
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

        public async Task<Response> RemoveCustomer(int customerId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.DeleteCustomerProc;

                var parameters = new
                {
                    id = customerId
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
