using CDTR.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Repository
{
    public interface ILocationRepository
    {
        public Task<Response> GetCountry();
        public Task<Response> GetState(int? countryId);
        public Task<Response> GetCity(int? stateId);
    }
}
