using BusinessLayer.DTOs.WishlistDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WishlistItemController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistItemController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseWishlistItemDto>>> GetWishlistItems(
        [FromQuery] GetManyWishlistItemsDto getManyWishlistItemsDto
    )
    {
        return Ok(await _wishlistService.GetAllAsync(getManyWishlistItemsDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseWishlistItemDto>> GetWishlistItem(int id)
    {
        var responseWishlistItemDto = await _wishlistService.GetWishlistItemByIdAsync(id);

        if (responseWishlistItemDto == null)
            return NotFound();

        return responseWishlistItemDto;
    }

    [HttpPost]
    public async Task<ActionResult<ResponseWishlistItemDto>> PostWishlistItem(
        [FromBody] AddWishlistItemDto addWishlistItemDto
    )
    {
        var newWishlistItem = await _wishlistService.AddWishlistItemAsync(addWishlistItemDto);

        return Ok(newWishlistItem);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWishlistItem(int id)
    {
        var deletedWishlistItem = await _wishlistService.DeleteWishlistItemByIdAsync(id);

        if (deletedWishlistItem == null)
            return NotFound();

        return Ok(deletedWishlistItem);
    }
}
