using AutoMapper;
using BusinessLayer.DTOs.OrderDTOs;
using DataAccessLayer.Entities;

namespace BusinessLayer.Mappers;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<AddOrderDto, Order>();
        CreateMap<Order, ResponseOrderDto>();
        CreateMap<UpdateOrderDto, Order>();
        CreateMap<OrderItem, ResponseOrderItemDto>();
        CreateMap<CartItem, OrderItem>()
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Book.Price));
    }
}
