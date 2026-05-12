using E_CommerceWebsite.Core.Domain.Models;
using E_CommerceWebSite.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebsite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;

        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        // GET all cart items
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _cartItemService.GetAllCartItemsAsync();
            return Ok(items);
        }

        // GET by id
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _cartItemService.GetCartItemByIdAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        // ADD cart item
        [HttpPost]
        public async Task<IActionResult> Add(CartItem cartItem)
        {
            await _cartItemService.AddCartItemAsync(cartItem);
            return Ok("Cart Item Added");
        }

        // UPDATE cart item
        [HttpPut]
        public async Task<IActionResult> Update(CartItem cartItem)
        {
            await _cartItemService.UpdateCartItemAsync(cartItem);
            return Ok("Cart Item Updated");
        }

        // DELETE cart item
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _cartItemService.DeleteCartItemAsync(id);
            return Ok("Cart Item Deleted");
        }
    }
}
