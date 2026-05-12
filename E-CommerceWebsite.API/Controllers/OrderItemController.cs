using E_CommerceWebsite.Core.Domain.Models;
using E_CommerceWebSite.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebsite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _orderItemService.GetAllOrderItemsAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _orderItemService.GetOrderItemByIdAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Add(OrderItem orderItem)
        {
            await _orderItemService.AddOrderItemAsync(orderItem);
            return Ok("Order Item Added");
        }

        [HttpPut]
        public async Task<IActionResult> Update(OrderItem orderItem)
        {
            await _orderItemService.UpdateOrderItemAsync(orderItem);
            return Ok("Order Item Updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _orderItemService.DeleteOrderItemAsync(id);
            return Ok("Order Item Deleted");
        }
    }
}
