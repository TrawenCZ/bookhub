using BusinessLayer.DTOs.CartDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IMemoryCache _memoryCache;
    private readonly MemoryCacheEntryOptions _cacheEntryOptions;

    public CartController(ICartService cartService, IMemoryCache memoryCache)
    {
        _cartService = cartService;
        _memoryCache = memoryCache;
        _cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(
            TimeSpan.FromMinutes(1)
        );
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<IEnumerable<ResponseCartItemDto>>> GetCart(int userId)
    {
        string cacheKey = $"CartByUserId_{userId}";
        if (!_memoryCache.TryGetValue(cacheKey, out IEnumerable<ResponseCartItemDto>? cartDto))
        {
            cartDto = await _cartService.GetCartItemsByUserIdAsync(userId);

            if (cartDto == null)
            {
                return NotFound();
            }

            _memoryCache.Set(cacheKey, cartDto, _cacheEntryOptions);
        }
        return Ok(cartDto);
    }

    [HttpPost]
    public async Task<ActionResult<ResponseCartItemDto>> PostCartItem(
        [FromBody] AddCartItemDto addCartItemDto
    )
    {
        var newCart = await _cartService.AddCartItemAsync(addCartItemDto);
        if (newCart == null)
        {
            return NotFound();
        }
        return Ok(newCart);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteCartItem([FromBody] RemoveCartItemDto removeCartItemDto)
    {
        var deletedCartItem = await _cartService.RemoveCartItemAsync(removeCartItemDto);

        if (deletedCartItem == null)
        {
            return NotFound();
        }

        return Ok(deletedCartItem);
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> DeleteCart(int userId)
    {
        await _cartService.DeleteCartItemsByUserIdAsync(userId);
        return Ok();
    }
}
