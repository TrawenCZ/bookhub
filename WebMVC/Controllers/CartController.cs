using BusinessLayer.DTOs.CartDTOs;
using BusinessLayer.DTOs.OrderDTOs;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;
using WebMVC.Models;
using WebMVC.Models.Cart;

namespace WebMVC.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly IOrderService _orderService;
    private readonly ICartService _cartService;
    private readonly IGiftCardService _giftCardService;
    private readonly UserManager<LocalIdentityUser> _userManager;

    public CartController(
        IOrderService orderService,
        ICartService cartService,
        IGiftCardService giftCardService,
        UserManager<LocalIdentityUser> userManager
    )
    {
        _orderService = orderService;
        _cartService = cartService;
        _giftCardService = giftCardService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return NotFound();
        }

        var cartContent = (await _cartService.GetCartItemsByUserIdAsync((int)userId))?.ToList();

        var appliedGiftCards = await _giftCardService.GetAppliedGiftCardCodesByUserIdAsync(
            (int)userId
        );

        return View(
            new CartViewModel()
            {
                CartItems = cartContent ?? new List<ResponseCartItemDto>(),
                AppliedGiftCardCodes = appliedGiftCards,
                Subtotal = cartContent?.Sum(ci => ci.Price * ci.Quantity) ?? 0,
            }
        );
    }

    [Route("Cart/Add-One/{bookId}")]
    public async Task<IActionResult> AddToCart(int bookId)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var result = await _cartService.AddCartItemAsync(
            new() { BookId = bookId, UserId = (int)userId }
        );
        if (result == null)
        {
            return View(
                "_ErrorMessage",
                new ErrorMessageViewModel()
                {
                    Title = "Could not add item to cart. Please contact support.",
                }
            );
        }
        return RedirectToAction("Index");
    }

    [Route("Cart/Remove-One/{bookId}")]
    public async Task<IActionResult> RemoveFromCart(int bookId)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var result = await _cartService.RemoveCartItemAsync(
            new() { BookId = bookId, UserId = (int)userId }
        );
        if (result == null)
        {
            return View(
                "_ErrorMessage",
                new ErrorMessageViewModel()
                {
                    Title = "Could not add item to cart. Please contact support.",
                }
            );
        }
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> ApplyGiftCardCode([FromForm] string giftCardCode)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var successfullyApplied = await _giftCardService.ApplyGiftCardCodeAsync(
            giftCardCode,
            (int)userId
        );

        if (!successfullyApplied)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Gift Card Code"));
            ;
        }

        return RedirectToAction("Index");
    }

    [Route("Cart/WithdrawGiftCardCode/{giftCardCodeId}")]
    public async Task<IActionResult> WithdrawGiftCardCode(int giftCardCodeId)
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var successfullyWithdrawn = await _giftCardService.WithdrawGiftCardCodeAsync(
            giftCardCodeId,
            (int)userId
        );

        if (!successfullyWithdrawn)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Gift Card Code"));
            ;
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> CreateOrder()
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return NotFound();
        }
        var appliedGiftCardCodes = await _giftCardService.GetAppliedGiftCardCodesByUserIdAsync(
            (int)userId
        );

        var addOrderDto = new AddOrderDto()
        {
            UserId = (int)userId,
            GiftCardCodeIds = appliedGiftCardCodes.Select(gcc => gcc.Id).ToList(),
        };

        var newOrder = await _orderService.AddOrderAsync(addOrderDto);
        if (newOrder == null)
        {
            return NotFound();
        }

        return View("OrderConfirmation", newOrder);
    }
}
