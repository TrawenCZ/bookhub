using AutoMapper;
using BusinessLayer.DTOs.CartDTOs;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class CartService : AbstractService, ICartService
{
    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<ResponseCartItemDto?> AddCartItemAsync(AddCartItemDto addCartItemDto)
    {
        var userExists = await _unitOfWork.UserRepository.ExistsByIdAsync(addCartItemDto.UserId);
        var bookExists = await _unitOfWork.BookRepository.ExistsByIdAsync(addCartItemDto.BookId);

        if (!userExists || !bookExists)
        {
            return null;
        }

        var itemToAdd = _unitOfWork
            .CartItemRepository.GetQueryable()
            .FirstOrDefault(item =>
                item.UserId == addCartItemDto.UserId && item.BookId == addCartItemDto.BookId
            );
        if (itemToAdd == null)
        {
            itemToAdd = new CartItem()
            {
                UserId = addCartItemDto.UserId,
                BookId = addCartItemDto.BookId,
                Quantity = 1,
            };
            _unitOfWork.CartItemRepository.Add(itemToAdd);
        }
        else
        {
            itemToAdd.Quantity++;
        }

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseCartItemDto>(itemToAdd);
    }

    public async Task<ResponseCartItemDto?> RemoveCartItemAsync(RemoveCartItemDto removeCartItemDto)
    {
        var itemToDelete = _unitOfWork
            .CartItemRepository.GetQueryable()
            .FirstOrDefault(item =>
                item.UserId == removeCartItemDto.UserId && item.BookId == removeCartItemDto.BookId
            );

        if (itemToDelete == null)
        {
            return null;
        }

        if (itemToDelete.Quantity <= 1)
        {
            _unitOfWork.CartItemRepository.Delete(itemToDelete);
        }
        else
        {
            itemToDelete.Quantity--;
        }
        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseCartItemDto>(itemToDelete);
    }

    public async Task DeleteCartItemsByUserIdAsync(int userId)
    {
        var userExists = await _unitOfWork.UserRepository.ExistsByIdAsync(userId);
        if (!userExists)
        {
            return;
        }
        var itemsToDelete = _unitOfWork
            .CartItemRepository.GetQueryable()
            .Where(item => item.UserId == userId);
        foreach (var item in itemsToDelete)
        {
            _unitOfWork.CartItemRepository.Delete(item);
        }
        await _unitOfWork.CommitAsync();
    }

    public async Task<List<ResponseCartItemDto>?> GetCartItemsByUserIdAsync(int userId)
    {
        if (!await _unitOfWork.UserRepository.ExistsByIdAsync(userId))
        {
            return null;
        }
        var cartItems = await _unitOfWork
            .CartItemRepository.GetQueryableAsNoTracking()
            .Where(item => item.UserId == userId)
            .ToListAsync();
        return cartItems.Count == 0
            ? null
            : cartItems.Select(_mapper.Map<ResponseCartItemDto>).ToList();
        ;
    }
}
