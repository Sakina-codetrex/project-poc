using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Service
{
    public interface ISchoolServices
    {
        public Task<Response> GetAllSchool();
        public Task<Response> RemoveSchool(int id);
        public Task<Response> RegisterSchool(SchoolRequest request);



    }
}
