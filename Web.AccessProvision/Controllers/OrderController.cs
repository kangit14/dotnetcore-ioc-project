using Microsoft.AspNetCore.Mvc;
using Web.AccessProvision.Services;

namespace Web.AccessProvision.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("customer/{customerId}")]
        public IActionResult GetByCustomer(int customerId) =>
            Ok(_orderService.GetCustomerOrders(customerId));
       
    }
}
