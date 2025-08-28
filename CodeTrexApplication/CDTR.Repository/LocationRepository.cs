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
    public class LocationRepository : ILocationRepository
    {

        private readonly ILogger<LocationRepository> _logger;
        private readonly IDapperContext _context;
        private string procedureName = string.Empty;

        public LocationRepository(IDapperContext context, ILogger<LocationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Response> GetCity(int? stateId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.GetCityProc;
                var parameters = new
                {
                    StateId = stateId
                };
                var cities = await _context.ExecuteStoredProcedureAsync<CityResponse>(procedureName, parameters);
                response.statusCode = cities.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = cities.Count() == 0 ? "Data not found" : "Success";
                response.data = cities;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> GetCountry()
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.GetCountryProc;
                var countries = await _context.ExecuteStoredProcedureAsync<CountryResponse>(procedureName, null);
                response.statusCode = countries.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = countries.Count() == 0 ? "Data not found" : "Success";
                response.data = countries;
            }
            catch (Exception ex)
            {
                response.statusCode = (int)HttpStatusCode.InternalServerError;
                response.message = ex.Message;
                _logger.LogError(ex.Message);
            }
            return response;
        }

        public async Task<Response> GetState(int? countryId)
        {
            Response response = new Response();
            try
            {
                procedureName = Constants.GetStateProc;
                var parameters = new
                {
                    CountryId = countryId
                };
                var states = await _context.ExecuteStoredProcedureAsync<StateResponse>(procedureName, parameters);
                response.statusCode = states.Count() == 0 ? (int)HttpStatusCode.NotFound : (int)HttpStatusCode.OK;
                response.message = states.Count() == 0 ? "Data not found" : "Success";
                response.data = states;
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
