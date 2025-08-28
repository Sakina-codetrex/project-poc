using Azure;
using CDTR.Common;
using CDTR.Interface.Repository;
using CDTR.Models;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Response = CDTR.Common.Response;

namespace CDTR.Repository
{
    public class SchoolRepository : ISchoolRepository
    {

        private readonly ILogger<SchoolRepository> _logger;
        private readonly IDapperContext _context;
        private string procedureName = string.Empty;

        public SchoolRepository(IDapperContext context, ILogger<SchoolRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Response> GetAllSchool()
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.GetAllSchoolProc;


                var schools = await _context.ExecuteStoredProcedureAsync<SchoolResponse>(procedureName, null);
                // Assuming no parameters are needed
                response.statusCode = schools.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = schools.Count() == 0 ? "Data Not Found" : "Success";
                response.data = schools;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);

            }
            return response;
        }

        public async Task<Response> RegisterSchool(SchoolRequest request)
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
        public async Task<Response> RemoveSchool(int schoolId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.DeleteSchoolProc;

                var parameters = new
                {
                    id = schoolId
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
       
        

        
 


 

