using Web.AccessProvision.Models;

namespace Web.AccessProvision.Repositories
{
    public interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();
        Customer? GetById(int id);
    }
}
