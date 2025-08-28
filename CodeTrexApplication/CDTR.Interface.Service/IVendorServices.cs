using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Service
{
    public interface IVendorServices
    {
        public Task<Response> GetAllVendor();
        public Task<Response> RemoveVendor(int id);
        public Task<Response> RegisterVendor(VendorRequest  request);


    }
}
