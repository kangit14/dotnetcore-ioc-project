using Web.AccessProvision.Models;

namespace Web.AccessProvision.Repositories
{
    public class CustomerRepository: ICustomerRepository
    {
        private readonly List<Customer> _customers = new()
        {
            new Customer { Id = 1, Name = "Alice" },
            new Customer { Id = 2, Name = "Bob" }
        };
        public IEnumerable<Customer> GetAll() => _customers;
        public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);
    }
}
