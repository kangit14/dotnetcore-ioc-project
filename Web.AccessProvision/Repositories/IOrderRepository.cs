using Web.AccessProvision.Models;

namespace Web.AccessProvision.Repositories
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetOrdersByCustomer(int customerId);
    }
}
