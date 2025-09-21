using BusinessLayer.DTOs.GiftCardDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GiftCardController : Controller
{
    private readonly IGiftCardService _giftCardService;

    public GiftCardController(IGiftCardService giftCardService)
    {
        _giftCardService = giftCardService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseGiftCardDto>> GetGiftCard(int id)
    {
        var responseGiftCardDto = await _giftCardService.GetGiftCardByIdAsync(id);

        if (responseGiftCardDto == null)
        {
            return NotFound();
        }

        return responseGiftCardDto;
    }

    [HttpPut]
    public async Task<IActionResult> PutGiftCard([FromBody] UpdateGiftCardDto updateGiftCardDto)
    {
        var oldUpdatedGiftCard = await _giftCardService.UpdateGiftCardAsync(updateGiftCardDto);
        if (oldUpdatedGiftCard == null)
        {
            return NotFound();
        }

        return Ok(oldUpdatedGiftCard);
    }

    [HttpPost]
    public async Task<ActionResult<ResponseGiftCardDto>> PostGiftCard(
        [FromBody] AddGiftCardDto addGiftCardDto
    )
    {
        var newGiftCard = await _giftCardService.AddGiftCardAsync(addGiftCardDto);

        return Ok(newGiftCard);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGiftCard(int id)
    {
        var deletedGiftCard = await _giftCardService.DeleteGiftCardByIdAsync(id);

        if (deletedGiftCard == null)
        {
            return NotFound();
        }

        return Ok(deletedGiftCard);
    }
}
