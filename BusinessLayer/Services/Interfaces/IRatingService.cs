using BusinessLayer.DTOs.RatingDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IRatingService
{
    Task<IEnumerable<ResponseRatingDto>> GetAllAsync(GetManyRatingsDto getManyRatingsDto);
    Task<IEnumerable<ResponseRatingDto>> GetAllByUserIdAsync(
        GetManyRatingsDto getManyRatingsDto,
        int userId
    );
    Task<IEnumerable<ResponseRatingDto>> GetAllByBookIdAsync(
        GetManyRatingsDto getManyRatingsDto,
        int bookId
    );
    Task<ResponseRatingDto> AddRatingAsync(AddRatingDto addRatingDto);
    Task<ResponseRatingDto?> DeleteRatingByIdAsync(int id);
}
