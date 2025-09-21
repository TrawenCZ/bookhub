using BusinessLayer.DTOs.BookDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IBookService
{
    Task<IEnumerable<ResponseBookDto>> GetAllAsync(GetManyBooksDto getManyBooksDto);
    Task<ResponseDetailedBookDto> AddBookAsync(AddBookDto addBookDto);
    Task<ResponseDetailedBookDto?> UpdateBookAsync(UpdateBookDto updateBookDto);
    Task<ResponseDetailedBookDto?> GetBookByIdAsync(int id);
    Task<T?> GetBookByIdAsAsync<T>(int id);
    Task<ResponseBookDto?> DeleteBookByIdAsync(int id);
    Task<bool> BookExistsByIdAsync(int id);
}
