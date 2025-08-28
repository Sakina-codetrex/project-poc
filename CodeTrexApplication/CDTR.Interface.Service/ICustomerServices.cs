using CDTR.Common;
using CDTR.Models;


namespace CDTR.Interface.Service
{
     public interface ICustomerServices
    {
        public Task<Response> GetAllCustomer();
        public Task<Response> RemoveCustomer(int id);
        public Task<Response> RegisterCustomer(CustomerRequest request);





    }
}
