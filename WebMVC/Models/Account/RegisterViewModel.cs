using System.ComponentModel.DataAnnotations;

namespace WebMVC.Models.Account;

public class RegisterViewModel : PasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}
