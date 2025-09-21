using BusinessLayer.DTOs.AuthorDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<ResponseAuthorDto>> GetAllAsync(GetManyAuthorsDto getManyAuthorsDto);
    Task<ResponseDetailedAuthorDto> AddAuthorAsync(AddAuthorDto addAuthorDto);
    Task<ResponseDetailedAuthorDto?> UpdateAuthorAsync(UpdateAuthorDto updateAuthorDto);
    Task<ResponseDetailedAuthorDto?> DeleteAuthorByIdAsync(int id);
    Task<ResponseDetailedAuthorDto?> GetAuthorByIdAsync(int id);
    Task<T?> GetGenreByIdAsAsync<T>(int id);
}
