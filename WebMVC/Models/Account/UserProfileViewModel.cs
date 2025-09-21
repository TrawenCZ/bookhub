using BusinessLayer.DTOs.OrderDTOs;

namespace WebMVC.Models.Account;

public class UserProfileViewModel
{
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public List<ResponseOrderDto> Orders { get; set; }
}
