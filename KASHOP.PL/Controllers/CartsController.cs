using KASHOP.BLL;
using KASHOP.DAL.DTO.Requests;
using KASHOP.PL.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartsController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _cartService.GetCartAsync(userId, cancellationToken);

            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddToCart(AddToCartRequest request, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _cartService.AddToCartAsync(userId, request, cancellationToken);

            return result.IsSuccess ? NoContent() : result.ToErrorResponse();
        }
    }
}
