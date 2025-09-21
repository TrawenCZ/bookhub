using AutoMapper;
using BusinessLayer.DTOs.OrderDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using DataAccessLayer.Enums;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class OrderService : AbstractService, IOrderService
{
    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<IEnumerable<ResponseOrderDto>> GetAllAsync(GetManyOrderDto getManyOrdersDto)
    {
        var result = await _unitOfWork
            .OrderRepository.GetQueryableAsNoTracking()
            .Where(p =>
                p.TotalPrice >= getManyOrdersDto.TotalPriceFrom
                && p.TotalPrice <= getManyOrdersDto.TotalPriceTo
            )
            .Where(p => p.UserId == getManyOrdersDto.UserId)
            .MemberContainsId(getManyOrdersDto.IncludesItemId, p => p.OrderItems)
            .OrderByDescending(p => p.CreatedAt)
            .HandlePaging(getManyOrdersDto)
            .ToListAsync();
        return result.Select(p => _mapper.Map<ResponseOrderDto>(p));
    }

    public async Task<ResponseOrderDto?> AddOrderAsync(AddOrderDto addOrderDto)
    {
        var user = await _unitOfWork.UserRepository.GetByIdAsync(addOrderDto.UserId);
        if (user == null)
        {
            return null;
        }

        var transactionHandler = await _unitOfWork.BeginTransaction();

        var giftCardCodes = await _unitOfWork
            .GiftCardCodeRepository.GetQueryable()
            .Where(gcc => addOrderDto.GiftCardCodeIds.Any(gccId => gccId == gcc.Id))
            .ToListAsync();

        if (
            giftCardCodes.Count != addOrderDto.GiftCardCodeIds.Count
            || giftCardCodes.Any(gcc =>
                gcc.IsRedeemed
                || (gcc.GiftCard.ValidFrom != null && gcc.GiftCard.ValidFrom > DateTime.Now)
                || (gcc.GiftCard.ValidUntil != null && gcc.GiftCard.ValidUntil < DateTime.Now)
            )
        )
        {
            await transactionHandler.RollbackAsync();
            return null;
        }

        foreach (var giftCardCode in giftCardCodes)
        {
            if (giftCardCode.AppliedBy != null)
            {
                giftCardCode.AppliedBy.Clear();
            }
        }

        await _unitOfWork.CommitAsync();

        var cartItems = await _unitOfWork
            .CartItemRepository.GetQueryable()
            .Where(ci => ci.UserId == addOrderDto.UserId)
            .ToListAsync();

        if (cartItems.Count == 0)
        {
            await transactionHandler.RollbackAsync();
            return null;
        }

        var newOrder = new Order()
        {
            User = user,
            UserId = user.Id,
            Status = OrderStatus.Created,
            RedeemedGiftCardCodes = giftCardCodes,
            OrderItems = new List<OrderItem>(),
        };
        _unitOfWork.OrderRepository.Add(newOrder);

        var orderItems = cartItems.Select(ci =>
        {
            var newItem = new OrderItem()
            {
                BookId = ci.BookId,
                OrderId = newOrder.Id,
                Price = ci.Book.Price,
                Quantity = ci.Quantity,
            };
            newOrder.OrderItems.Add(newItem);
            return newItem;
        });

        newOrder.TotalPrice = decimal.Max(
            0,
            orderItems.Sum(i => i.Price * i.Quantity) - giftCardCodes.Sum(gcc => gcc.GiftCard.Value)
        );
        cartItems.ForEach(_unitOfWork.CartItemRepository.Delete);

        await _unitOfWork.CommitAsync();

        await transactionHandler.CommitAsync();

        return _mapper.Map<ResponseOrderDto>(newOrder);
    }

    public async Task<ResponseOrderDto?> UpdateOrderAsync(UpdateOrderDto updateOrderDto)
    {
        var orderToUpdate = await _unitOfWork.OrderRepository.GetByIdAsync(updateOrderDto.Id);

        if (orderToUpdate == null)
        {
            return null;
        }

        if (updateOrderDto.Status != null)
        {
            orderToUpdate.Status = (OrderStatus)updateOrderDto.Status;
        }

        if (updateOrderDto.OrderIdsWithQuantity != null)
        {
            var orderItems = await OrderItemsDictToList(
                updateOrderDto.OrderIdsWithQuantity,
                orderToUpdate.UserId,
                orderToUpdate.Id
            );
        }

        orderToUpdate.UserId =
            updateOrderDto.BuyerId == null ? orderToUpdate.UserId : (int)updateOrderDto.BuyerId;

        _unitOfWork.SetManyUnchangedState(orderToUpdate.OrderItems);
        _unitOfWork.SetUnchangedState(orderToUpdate.User);
        orderToUpdate.TotalPrice = orderToUpdate.OrderItems?.Sum(pi => pi.Price) ?? 0;

        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseOrderDto>(orderToUpdate);
    }

    public async Task<ResponseOrderDto?> GetOrderByIdAsync(int id)
    {
        var order = await _unitOfWork.OrderRepository.GetByIdAsync(id);
        return order is null ? null : _mapper.Map<ResponseOrderDto>(order);
    }

    public async Task<T?> GetOrderByIdAsAsync<T>(int id)
    {
        var order = await _unitOfWork.OrderRepository.GetByIdAsync(id);
        return order is null ? default : _mapper.Map<T>(order);
    }

    public async Task<ResponseOrderDto?> DeleteOrderByIdAsync(int id)
    {
        var orderToDelete = await _unitOfWork.OrderRepository.GetByIdAsync(id);
        if (orderToDelete == null)
        {
            return null;
        }

        _unitOfWork.OrderRepository.MarkAsDeleted(orderToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseOrderDto>(orderToDelete);
    }

    public async Task<bool> OrderExistsByIdAsync(int id)
    {
        return await _unitOfWork.OrderRepository.ExistsByIdAsync(id);
    }

    private async Task<List<OrderItem>?> OrderItemsDictToList(
        Dictionary<int, int> dict,
        int userId,
        int orderId
    )
    {
        var result = new List<OrderItem>();
        foreach (var item in dict)
        {
            var bookToAdd = await _unitOfWork.BookRepository.GetByIdAsync(item.Key);
            if (bookToAdd == null)
            {
                return null;
            }
            var newItem = new OrderItem()
            {
                BookId = bookToAdd.Id,
                OrderId = orderId,
                Price = bookToAdd.Price,
                Quantity = item.Value,
            };
            result.Add(newItem);
        }
        return result;
    }
}
