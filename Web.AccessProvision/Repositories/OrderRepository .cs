using Web.AccessProvision.Models;

namespace Web.AccessProvision.Repositories
{
    public class OrderRepository: IOrderRepository
    {
        private readonly List<Order> _orders = new()
        {
            new Order { Id = 1, CustomerId = 1, Product = "Laptop" },
            new Order { Id = 2, CustomerId = 1, Product = "Phone" },
            new Order { Id = 3, CustomerId = 2, Product = "Tablet" }
        };

        public IEnumerable<Order> GetOrdersByCustomer(int customerId) =>
            _orders.Where(o => o.CustomerId == customerId);
    }
}
