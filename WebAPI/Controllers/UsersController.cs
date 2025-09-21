using BusinessLayer.DTOs.UserDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseUserDto>>> GetUsers(
        [FromQuery] GetManyUsersDto getManyUsersDto
    )
    {
        var users = await _userService.GetAllAsync(getManyUsersDto);
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseDetailedUserDto>> GetUserById(int id)
    {
        var responseDetailedUserDto = await _userService.GetUserByIdAsync(id);
        if (responseDetailedUserDto == null)
        {
            return NotFound();
        }

        return responseDetailedUserDto;
    }

    [HttpPut]
    public async Task<ActionResult<ResponseDetailedUserDto>> PutUser(
        [FromBody] UpdateUserDto updateUserDto
    )
    {
        var updatedUser = await _userService.UpdateUserAsync(updateUserDto);
        if (updatedUser == null)
        {
            return NotFound();
        }

        return Ok(updatedUser);
    }

    [HttpPost]
    public async Task<ActionResult<ResponseDetailedUserDto>> PostUser(
        [FromBody] AddUserDto addUserDto
    )
    {
        var newUser = await _userService.AddUserAsync(addUserDto);

        return Ok(newUser);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var deletedUser = await _userService.DeleteUserByIdAsync(id);

        if (deletedUser == null)
        {
            return NotFound();
        }

        return Ok(deletedUser);
    }
}
