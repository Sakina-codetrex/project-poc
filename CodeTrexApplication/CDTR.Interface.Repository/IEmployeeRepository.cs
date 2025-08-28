using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Repository
{
    public interface IEmployeeRepository
    {
        public Task<Response> GetAllEmployee();
        public Task<Response> RemoveEmployee(int employeeId);

        public Task<Response> RegisterEmployee(EmployeeRequest request);


    }
}
