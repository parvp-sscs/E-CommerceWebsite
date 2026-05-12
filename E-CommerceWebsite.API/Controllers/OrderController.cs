using E_CommerceWebsite.Core.Domain.Models;
using E_CommerceWebSite.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebsite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET all orders
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        // GET order by id
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            return Ok(order);
        }

        // CREATE order
        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            await _orderService.AddOrderAsync(order);
            return Ok("Order Created Successfully");
        }

        // UPDATE order
        [HttpPut]
        public async Task<IActionResult> Update(Order order)
        {
            await _orderService.UpdateOrderAsync(order);
            return Ok("Order Updated Successfully");
        }

        // DELETE order
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _orderService.DeleteOrderAsync(id);
            return Ok("Order Deleted Successfully");
        }
    }
}
