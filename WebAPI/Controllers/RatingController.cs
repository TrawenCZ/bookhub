using BusinessLayer.DTOs.RatingDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RatingController : ControllerBase
{
    private readonly IRatingService _ratingService;

    public RatingController(IRatingService ratingService)
    {
        _ratingService = ratingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseRatingDto>>> GetRatings(
        [FromQuery] GetManyRatingsDto getManyRatingsDto
    )
    {
        var ratings = await _ratingService.GetAllAsync(getManyRatingsDto);
        return Ok(ratings);
    }

    [HttpGet("user/{id}")]
    public async Task<ActionResult<ResponseRatingDto>> GetRatingsByUserId(
        [FromQuery] GetManyRatingsDto getManyRatingsDto,
        int userId
    )
    {
        var ratings = await _ratingService.GetAllByUserIdAsync(getManyRatingsDto, userId);
        return Ok(ratings);
    }

    [HttpGet("book/{id}")]
    public async Task<ActionResult<ResponseRatingDto>> GetRatingsByBookId(
        [FromQuery] GetManyRatingsDto getManyRatingsDto,
        int bookId
    )
    {
        var books = await _ratingService.GetAllByBookIdAsync(getManyRatingsDto, bookId);
        return Ok(books);
    }

    [HttpPost]
    public async Task<ActionResult<ResponseRatingDto>> PostRating(
        [FromBody] AddRatingDto addRatingDto
    )
    {
        var newRating = await _ratingService.AddRatingAsync(addRatingDto);

        return Ok(newRating);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRating(int id)
    {
        var deletedRating = await _ratingService.DeleteRatingByIdAsync(id);

        if (deletedRating == null)
        {
            return NotFound();
        }

        return Ok(deletedRating);
    }
}
