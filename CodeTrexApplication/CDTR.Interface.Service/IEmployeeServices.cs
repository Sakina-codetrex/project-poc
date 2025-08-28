using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Service
{
    public interface IEmployeeServices
    {
        public Task<Response> GetAllEmployee();
        public Task<Response> RemoveEmployee(int id);
        public Task<Response> RegisterEmployee(EmployeeRequest request);


    }
}
