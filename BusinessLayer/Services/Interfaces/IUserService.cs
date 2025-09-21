using BusinessLayer.DTOs.UserDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<ResponseUserDto>> GetAllAsync(GetManyUsersDto getManyUsersDto);
    Task<ResponseUserDto> AddUserAsync(AddUserDto addUserDto);
    Task<ResponseUserDto?> UpdateUserAsync(UpdateUserDto updateUserDto);
    Task<ResponseDetailedUserDto?> GetUserByIdAsync(int id);
    Task<ResponseUserDto?> DeleteUserByIdAsync(int id);
    Task<bool> UserExistsByIdAsync(int id);
}
