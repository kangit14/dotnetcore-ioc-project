using Microsoft.AspNetCore.Mvc;
using Web.AccessProvision.Services;

namespace Web.AccessProvision.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_customerService.GetCustomers());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customerService.GetCustomer(id);
            return customer == null ? NotFound() : Ok(customer);
        }    

    }
}
