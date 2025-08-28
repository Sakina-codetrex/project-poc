using CDTR.Common;
using CDTR.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Interface.Repository
{
    public interface IVendorRepository
    {
        public Task<Response> GetAllVendor();
        public Task<Response> RemoveVendor(int vendorId);
        public Task<Response> RegisterVendor(VendorRequest request);




    }
}
