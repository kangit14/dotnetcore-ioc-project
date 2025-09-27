using Web.AccessProvision.Models;

namespace Web.AccessProvision.Services
{
    public interface ICustomerService
    {
        IEnumerable<Customer> GetCustomers();
        Customer? GetCustomer(int id);
    }
}
