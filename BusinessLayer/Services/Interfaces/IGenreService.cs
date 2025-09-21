using BusinessLayer.DTOs.GenreDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IGenreService
{
    Task<IEnumerable<ResponseGenreDto>> GetAllAsync(GetManyGenresDto getManyGenresDto);
    Task<ResponseGenreDto> AddGenreAsync(AddGenreDto addGenreDto);
    Task<ResponseGenreDto?> UpdateGenreAsync(UpdateGenreDto updateGenreDto);
    Task<ResponseGenreDto?> GetGenreByIdAsync(int id);
    Task<ResponseGenreDto?> DeleteGenreByIdAsync(int id);
    Task<T?> GetGenreByIdAsAsync<T>(int id);
}
