using CDTR.Common;
using CDTR.Models;

namespace CDTR.Interface.Repository
{
    public interface ICustomerRepository
    {
        public Task<Response> GetAllCustomer();

        public Task<Response> RemoveCustomer(int customerId);
        public Task<Response> RegisterCustomer(CustomerRequest request);

    }
}
