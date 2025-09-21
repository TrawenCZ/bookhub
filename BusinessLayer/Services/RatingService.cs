using AutoMapper;
using BusinessLayer.DTOs.RatingDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class RatingService : AbstractService, IRatingService
{
    public RatingService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<IEnumerable<ResponseRatingDto>> GetAllAsync(
        GetManyRatingsDto getManyRatingsDto
    )
    {
        var result = await _unitOfWork
            .RatingRepository.GetQueryableAsNoTracking()
            .Where(r =>
                r.StarRating >= getManyRatingsDto.RatingFrom
                && r.StarRating <= getManyRatingsDto.RatingTo
            )
            .HandlePaging(getManyRatingsDto)
            .ToListAsync();
        return result.Select(r => _mapper.Map<ResponseRatingDto>(r));
    }

    public async Task<IEnumerable<ResponseRatingDto>> GetAllByUserIdAsync(
        GetManyRatingsDto getManyRatingsDto,
        int userId
    )
    {
        var result = await _unitOfWork
            .RatingRepository.GetQueryableAsNoTracking()
            .Where(r =>
                r.UserId == userId
                && r.StarRating >= getManyRatingsDto.RatingFrom
                && r.StarRating <= getManyRatingsDto.RatingTo
            )
            .HandlePaging(getManyRatingsDto)
            .ToListAsync();
        return result.Select(r => _mapper.Map<ResponseRatingDto>(r));
    }

    public async Task<IEnumerable<ResponseRatingDto>> GetAllByBookIdAsync(
        GetManyRatingsDto getManyRatingsDto,
        int bookId
    )
    {
        var result = await _unitOfWork
            .RatingRepository.GetQueryableAsNoTracking()
            .Where(r =>
                r.BookId == bookId
                && r.StarRating >= getManyRatingsDto.RatingFrom
                && r.StarRating <= getManyRatingsDto.RatingTo
            )
            .HandlePaging(getManyRatingsDto)
            .ToListAsync();
        return result.Select(r => _mapper.Map<ResponseRatingDto>(r));
    }

    public async Task<ResponseRatingDto> AddRatingAsync(AddRatingDto addRatingDto)
    {
        var newRating = _mapper.Map<Rating>(addRatingDto);
        _unitOfWork.RatingRepository.Add(newRating);

        _unitOfWork.SetUnchangedState(newRating.User, newRating.Book);
        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseRatingDto>(newRating);
    }

    public async Task<ResponseRatingDto?> DeleteRatingByIdAsync(int id)
    {
        var ratingToDelete = await _unitOfWork.RatingRepository.GetByIdAsync(id);

        if (ratingToDelete == null)
        {
            return null;
        }

        _unitOfWork.RatingRepository.MarkAsDeleted(ratingToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseRatingDto>(ratingToDelete);
    }
}
