using AutoMapper;
using BusinessLayer.DTOs.UserDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, ResponseUserDto>();
        CreateMap<User, ResponseDetailedUserDto>();
        CreateMap<AddUserDto, User>();
        CreateMap<UpdateUserDto, User>();
    }
}
