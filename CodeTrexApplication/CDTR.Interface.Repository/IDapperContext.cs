using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Repository
{
    public  interface IDapperContext
    {
        public Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(string storedProcedureName, object parameters);
        public Task<T> ExecuteQueryFirstOrDefaultAsync<T>(string storedProcedureName, object parameters);
    }
}
