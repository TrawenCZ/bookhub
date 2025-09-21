using AutoMapper;
using BusinessLayer.DTOs.WishlistDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WishlistService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResponseWishlistItemDto>> GetAllAsync(
        GetManyWishlistItemsDto getManyWishlistsDto
    )
    {
        var result = await _unitOfWork
            .WishlistItemRepository.GetQueryableAsNoTracking()
            .Where(w =>
                getManyWishlistsDto.UserId == null || getManyWishlistsDto.UserId == w.UserId
            )
            .HandlePaging(getManyWishlistsDto)
            .ToListAsync();
        return result.Select(a => _mapper.Map<ResponseWishlistItemDto>(a));
    }

    public async Task<ResponseWishlistItemDto> AddWishlistItemAsync(
        AddWishlistItemDto addWishlistDto
    )
    {
        var newWishlist = _mapper.Map<WishlistItem>(addWishlistDto);
        _unitOfWork.WishlistItemRepository.Add(newWishlist);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseWishlistItemDto>(newWishlist);
    }

    public async Task<ResponseWishlistItemDto?> DeleteWishlistItemByIdAsync(int id)
    {
        var WishlistToDelete = await _unitOfWork.WishlistItemRepository.GetByIdAsync(id);

        if (WishlistToDelete == null)
            return null;

        _unitOfWork.WishlistItemRepository.Delete(WishlistToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseWishlistItemDto>(WishlistToDelete);
    }

    public async Task<ResponseWishlistItemDto?> DeleteWishlistItemAsync(int userId, int bookId)
    {
        var wishlistToDelete = await _unitOfWork
            .WishlistItemRepository.GetQueryable()
            .Where(wi => wi.UserId == userId && wi.BookId == bookId)
            .FirstOrDefaultAsync();

        if (wishlistToDelete == null)
        {
            return null;
        }

        _unitOfWork.WishlistItemRepository.Delete(wishlistToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseWishlistItemDto>(wishlistToDelete);
    }

    public async Task<ResponseWishlistItemDto?> GetWishlistItemByIdAsync(int id)
    {
        var wishlist = await _unitOfWork.WishlistItemRepository.GetByIdAsync(id);
        return wishlist is null ? null : _mapper.Map<ResponseWishlistItemDto>(wishlist);
    }

    public async Task<bool> IsWishlistedAsync(int userId, int bookId)
    {
        return await _unitOfWork
            .WishlistItemRepository.GetQueryableAsNoTracking()
            .AnyAsync(wi => wi.UserId == userId && wi.BookId == bookId);
    }
}
