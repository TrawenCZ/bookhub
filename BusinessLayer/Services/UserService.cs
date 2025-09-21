using AutoMapper;
using BusinessLayer.DTOs.UserDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class UserService : AbstractService, IUserService
{
    public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<IEnumerable<ResponseUserDto>> GetAllAsync(GetManyUsersDto getManyUsersDto)
    {
        var result = await _unitOfWork
            .UserRepository.GetQueryableAsNoTracking()
            .Where(u =>
                string.IsNullOrEmpty(getManyUsersDto.Username)
                || u.Username.Contains(getManyUsersDto.Username)
            )
            .HandlePaging(getManyUsersDto)
            .ToListAsync();
        return result.Select(u => _mapper.Map<ResponseUserDto>(u));
    }

    public async Task<ResponseUserDto> AddUserAsync(AddUserDto addUserDto)
    {
        var newUser = _mapper.Map<User>(addUserDto);
        _unitOfWork.UserRepository.Add(newUser);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseUserDto>(newUser);
    }

    public async Task<ResponseUserDto?> UpdateUserAsync(UpdateUserDto updateUserDto)
    {
        var userToUpdate = await _unitOfWork.UserRepository.GetByIdAsync(updateUserDto.Id);
        if (userToUpdate == null)
        {
            return null;
        }

        userToUpdate = _mapper.Map(updateUserDto, userToUpdate);

        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseUserDto>(userToUpdate);
    }

    public async Task<ResponseDetailedUserDto?> GetUserByIdAsync(int id)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
        return user is null ? null : _mapper.Map<ResponseDetailedUserDto>(user);
    }

    public async Task<ResponseUserDto?> DeleteUserByIdAsync(int id)
    {
        var userToDelete = await _unitOfWork.UserRepository.GetByIdAsync(id);

        if (userToDelete == null)
        {
            return null;
        }

        _unitOfWork.UserRepository.MarkAsDeleted(userToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseUserDto>(userToDelete);
    }

    public async Task<bool> UserExistsByIdAsync(int id)
    {
        return await _unitOfWork.UserRepository.ExistsByIdAsync(id);
    }
}
