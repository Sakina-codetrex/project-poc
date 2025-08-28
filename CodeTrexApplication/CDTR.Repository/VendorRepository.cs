using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Repository
{
    public class VendorRepository : IVendorRepository
    {

        private readonly ILogger<VendorRepository> _logger;
        private readonly IDapperContext _context;
        private string procedureName = string.Empty;

        public VendorRepository(IDapperContext context,ILogger<VendorRepository> logger)
        {
            _context = context;
            _logger = logger;
        }


        public Task<Response> EditVendor(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Response> GetAllVendor()
        {
            Response response = new Response();
            try
            {

                procedureName = Constants.GetAllVendorProc;


                var vendors = await _context.ExecuteStoredProcedureAsync<VendorResponse>(procedureName, null); // Assuming no parameters are needed
                response.statusCode = vendors.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = vendors.Count() == 0 ? "Data not found" : "Success";
                response.data = vendors;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> RegisterVendor(VendorRequest request)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.RegisterVendorProc;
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

        public async Task<Response> RemoveVendor(int vendorId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.DeleteVendorProc;

                var parameters = new
                {
                    id = vendorId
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
