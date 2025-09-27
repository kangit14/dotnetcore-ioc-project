using Web.AccessProvision.Models;
using Web.AccessProvision.Repositories;

namespace Web.AccessProvision.Services
{
    public class OrderService: IOrderService
    {
        private readonly IOrderRepository _orderRepo;

        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public IEnumerable<Order> GetCustomerOrders(int customerId) =>
            _orderRepo.GetOrdersByCustomer(customerId);
    }
}
