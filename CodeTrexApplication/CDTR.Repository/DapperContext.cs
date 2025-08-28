using CDTR.Interface.Repository;
using Dapper;
using Dapper.Contrib;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Repository
{
    public class DapperContext : IDapperContext
    {
        private readonly DbConnection _dbConnection;
        private readonly ILogger<DapperContext> _logger;
        private readonly IConfiguration _Configuration;
        public DapperContext(IConfiguration configuration, ILogger<DapperContext> logger) 
        {
            _Configuration = configuration;
            _dbConnection = new SqlConnection(_Configuration.GetConnectionString("DefaultConnection"));
            _logger = logger;

        }
        public async Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(string storedProcedureName, object parameters = null)
        {
            if (string.IsNullOrWhiteSpace(storedProcedureName))
                throw new ArgumentException("Stored procedure name cannot be null or empty.", nameof(storedProcedureName));

            try
            {
                if (_dbConnection.State != ConnectionState.Open)
                    await _dbConnection.OpenAsync();

                return await _dbConnection.QueryAsync<T>(
                    storedProcedureName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing stored procedure: {StoredProcedureName}", storedProcedureName);
                throw; // Rethrow the exception to ensure the caller is aware of the failure
            }
            finally
            {
                if (_dbConnection.State == ConnectionState.Open)
                    await _dbConnection.CloseAsync();
            }
        }

        public async Task<T> ExecuteQueryFirstOrDefaultAsync<T>(string storedProcedureName, object parameters = null)
        {
            if (string.IsNullOrWhiteSpace(storedProcedureName))
                throw new ArgumentException("Stored procedure name cannot be null or empty.", nameof(storedProcedureName));

            try
            {
                if (_dbConnection.State != ConnectionState.Open)
                    await _dbConnection.OpenAsync();

                return await _dbConnection.QueryFirstOrDefaultAsync<T>(
                    storedProcedureName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing stored procedure: {StoredProcedureName}", storedProcedureName);
                throw; // Rethrow the exception to ensure the caller is aware of the failure
            }
            finally
            {
                if (_dbConnection.State == ConnectionState.Open)
                    await _dbConnection.CloseAsync();
            }
        }
    }
}
