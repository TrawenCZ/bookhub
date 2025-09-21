using BusinessLayer.DTOs.GiftCardDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;

namespace WebMVC.Areas.Admin.Controllers;

public class GiftCardController : AdminAbstractController
{
    private readonly IGiftCardService _giftCardService;

    public GiftCardController(IGiftCardService giftCardService)
    {
        _giftCardService = giftCardService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var giftCard = await _giftCardService.GetGiftCardByIdAsync(id);
        if (giftCard == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("GiftCard"));
        }
        return View(giftCard);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AddGiftCardDto giftCardDto)
    {
        // Wanted to have global DateTime converter, but ASP.NET just refuses to accept it, even though we have similar to List<int> converter
        giftCardDto.ValidFrom = giftCardDto.ValidFrom?.ToUniversalTime();
        giftCardDto.ValidUntil = giftCardDto.ValidUntil?.ToUniversalTime();
        var newGiftCard = await _giftCardService.AddGiftCardAsync(giftCardDto);
        return View("Detail", newGiftCard);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var giftCardToEdit = await _giftCardService.GetGiftCardByIdAsAsync<UpdateGiftCardDto>(id);
        if (giftCardToEdit == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("GiftCard"));
        }

        return View(giftCardToEdit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateGiftCardDto updateGiftCardDto)
    {
        if (ModelState.IsValid)
        {
            var updatedGiftCard = await _giftCardService.UpdateGiftCardAsync(updateGiftCardDto);
            return View("Detail", updatedGiftCard);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }
}
