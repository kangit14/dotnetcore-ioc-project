using Web.AccessProvision.Models;

namespace Web.AccessProvision.Services
{
    public interface IOrderService
    {
        IEnumerable<Order> GetCustomerOrders(int customerId);
    }
}
