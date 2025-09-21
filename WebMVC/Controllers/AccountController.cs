using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;
using WebMVC.Models.Account;

namespace WebMVC.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<LocalIdentityUser> _userManager;
    private readonly SignInManager<LocalIdentityUser> _signInManager;
    private readonly IWishlistService _wishlistService;
    private readonly IOrderService _orderService;

    public AccountController(
        UserManager<LocalIdentityUser> userManager,
        SignInManager<LocalIdentityUser> signInManager,
        IWishlistService wishlistService,
        IOrderService orderService
    )
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _wishlistService = wishlistService;
        _orderService = orderService;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return Redirect("/");
        }
        if (ModelState.IsValid)
        {
            var user = new LocalIdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                User = new() { Username = model.Email },
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                // return RedirectToAction("Login", "Account");
                return Redirect("/");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        return View(model);
    }

    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return Redirect("/");
        }
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return Redirect("/");
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            await _signInManager.SignOutAsync();
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var orders = (await _orderService.GetAllAsync(new() { UserId = user.UserId })).ToList();
        var viewModel = user.Adapt<UserProfileViewModel>();
        viewModel.Orders = orders;
        return View(viewModel);
    }

    public IActionResult PasswordChangeForm()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (result.Succeeded)
            {
                // return RedirectToAction("Index", "Home");
                return RedirectToAction(
                    nameof(HomeController.Index),
                    nameof(HomeController).Replace("Controller", "")
                );
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }

        return View(model);
    }

    public async Task<IActionResult> Wishlist()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            await _signInManager.SignOutAsync();
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var wishlist = (
            await _wishlistService.GetAllAsync(new() { UserId = user.UserId })
        ).ToList();
        return View(
            new WishlistViewModel() { UserName = user.UserName ?? "", WishlistItems = wishlist }
        );
    }

    public IActionResult LoginSuccess()
    {
        return View();
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
