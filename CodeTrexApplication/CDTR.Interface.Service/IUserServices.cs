using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CDTR.Common;
using CDTR.Models;

namespace CDTR.Interface.Service
{
    public interface IUserServices
    {
        public Task<Response> GetAllUser();
        public Task<Response> RegisterUser(UserRequest userRequest);
        public Task<Response> EditUser(UserRequest userRequest);
        public Task<Response> RemoveUser(int id);


    }
}
