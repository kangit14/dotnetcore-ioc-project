using Web.AccessProvision.Models;
using Web.AccessProvision.Repositories;

namespace Web.AccessProvision.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerService(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public IEnumerable<Customer> GetCustomers() => _customerRepo.GetAll();

        public Customer? GetCustomer(int id) => _customerRepo.GetById(id);

    }
}
