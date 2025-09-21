using BusinessLayer.DTOs.OrderDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<ResponseOrderDto>> GetAllAsync(GetManyOrderDto getManyOrdersDto);
    Task<ResponseOrderDto?> AddOrderAsync(AddOrderDto addOrderDto);
    Task<ResponseOrderDto?> UpdateOrderAsync(UpdateOrderDto updateOrderDto);
    Task<ResponseOrderDto?> GetOrderByIdAsync(int id);
    Task<T?> GetOrderByIdAsAsync<T>(int id);
    Task<ResponseOrderDto?> DeleteOrderByIdAsync(int id);
    Task<bool> OrderExistsByIdAsync(int id);
}
