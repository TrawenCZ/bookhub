using BusinessLayer.DTOs.OrderDTOs;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;

namespace WebMVC.Areas.Admin.Controllers;

public class OrderController : AdminAbstractController
{
    private readonly IOrderService _orderService;
    private readonly UserManager<LocalIdentityUser> _userManager;

    public OrderController(IOrderService orderService, UserManager<LocalIdentityUser> userManager)
    {
        _orderService = orderService;
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var order = await _orderService.GetOrderByIdAsync(id);
        if (order == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Order"));
        }
        return View(order);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateNew()
    {
        var userId = (await _userManager.GetUserAsync(User))?.UserId;
        if (userId == null)
        {
            return NotFound();
        }
        var newOrder = await _orderService.AddOrderAsync(
            new AddOrderDto() { UserId = (int)userId }
        );
        return View("Detail", newOrder);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var orderToEdit = await _orderService.GetOrderByIdAsAsync<UpdateOrderDto>(id);
        if (orderToEdit == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("Order"));
        }

        return View(orderToEdit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(UpdateOrderDto updateOrderDto)
    {
        if (ModelState.IsValid)
        {
            var updatedOrder = await _orderService.UpdateOrderAsync(updateOrderDto);
            return View("Detail", updatedOrder);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }
}
