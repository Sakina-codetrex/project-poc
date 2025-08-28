using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Repository
{
    public interface ISchoolRepository
    {
        public Task<Response> GetAllSchool();
        public Task<Response> RemoveSchool(int schoolId);
        public Task<Response> RegisterSchool(SchoolRequest request);


    }
}
