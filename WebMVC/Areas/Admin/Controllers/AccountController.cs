using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebMVC.Helpers;
using WebMVC.Models;
using WebMVC.Models.Account;

namespace WebMVC.Areas.Admin.Controllers;

public class AccountController : AdminAbstractController
{
    private readonly UserManager<LocalIdentityUser> _userManager;

    public AccountController(UserManager<LocalIdentityUser> userManager)
    {
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult ResetPassword()
    {
        return View();
    }

    [HttpPost("Admin/Account/ResetPassword/By-Username/{userName}")]
    public async Task<IActionResult> ResetPasswordByUsername(
        string userName,
        PasswordViewModel newPasswordData
    )
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByNameAsync(userName);

            return await HandleReset(user, newPasswordData);
        }
        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }

    [HttpPost("Admin/Account/ResetPassword/By-Email/{email}")]
    public async Task<IActionResult> ResetPasswordByEmail(
        string email,
        PasswordViewModel newPasswordData
    )
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return await HandleReset(user, newPasswordData);
        }

        return View("_ErrorMessage", ModelState.ConvertErrorsToViewModel());
    }

    private async Task<IActionResult> HandleReset(
        LocalIdentityUser? user,
        PasswordViewModel passwordData
    )
    {
        if (user == null)
        {
            return View("_ErrorMessage", MessageResponseHelper.EntityNotFound("User"));
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, passwordData.Password);
        if (!result.Succeeded)
        {
            return View(
                "_ErrorMessage",
                new ErrorMessageViewModel()
                {
                    Title = "User could not be updated.",
                    Description = String.Join("\n", result.Errors),
                }
            );
        }

        return View(
            "_MessageView",
            new MessageViewModel()
            {
                MessagesWithClassNames = new() { ("Password successfully reseted.", "") },
            }
        );
    }
}
