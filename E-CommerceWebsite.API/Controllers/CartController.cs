using E_CommerceWebsite.Core.Domain.Models;
using E_CommerceWebSite.Application.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceWebsite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET: api/cart
        [HttpGet]
        public async Task<IActionResult> GetAllCarts()
        {
            var carts = await _cartService.GetAllCartsAsync();
            return Ok(carts);
        }

        // GET: api/cart/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCartById(int id)
        {
            var cart = await _cartService.GetCartByIdAsync(id);

            if (cart == null)
                return NotFound();

            return Ok(cart);
        }

        // POST: api/cart
        [HttpPost]
        public async Task<IActionResult> CreateCart(Cart cart)
        {
            await _cartService.AddCartAsync(cart);
            return Ok("Cart Created Successfully");
        }

        // PUT: api/cart
        [HttpPut]
        public async Task<IActionResult> UpdateCart(Cart cart)
        {
            await _cartService.UpdateCartAsync(cart);
            return Ok("Cart Updated Successfully");
        }

        // DELETE: api/cart/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCart(int id)
        {
            await _cartService.DeleteCartAsync(id);
            return Ok("Cart Deleted Successfully");
        }
    }
}
