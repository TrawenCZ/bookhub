using BusinessLayer.DTOs.GiftCardDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GiftCardCodeController : Controller
{
    private readonly IGiftCardService _giftCardService;

    public GiftCardCodeController(IGiftCardService giftCardService)
    {
        _giftCardService = giftCardService;
    }

    [HttpGet("{code}")]
    public async Task<ActionResult<ResponseGiftCardCodeDto>> GetGiftCardByCode(string code)
    {
        var responseGiftCardCodeDto = await _giftCardService.GetGiftCardCodeByCode(code);

        if (responseGiftCardCodeDto == null)
        {
            return NotFound();
        }

        return responseGiftCardCodeDto;
    }
}
