using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly IMemoryCache _memoryCache;
    private readonly MemoryCacheEntryOptions _cacheEntryOptions;

    public BooksController(IBookService bookService, IMemoryCache memoryCache)
    {
        _bookService = bookService;
        _memoryCache = memoryCache;
        _cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(
            TimeSpan.FromSeconds(10)
        );
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ResponseBookDto>>> GetBooks(
        [FromQuery] GetManyBooksDto getManyBooksDto
    )
    {
        var books = await _bookService.GetAllAsync(getManyBooksDto);

        return Ok(books);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseDetailedBookDto?>> GetBook(int id)
    {
        string cacheKey = $"BookById_{id}";
        if (!_memoryCache.TryGetValue(cacheKey, out ResponseDetailedBookDto? bookDto))
        {
            bookDto = await _bookService.GetBookByIdAsync(id);

            if (bookDto == null)
            {
                return NotFound();
            }

            _memoryCache.Set(cacheKey, bookDto, _cacheEntryOptions);
        }
        return bookDto;
    }

    [HttpPut]
    public async Task<IActionResult> PutBook([FromBody] UpdateBookDto updateBookDto)
    {
        var oldUpdatedBook = await _bookService.UpdateBookAsync(updateBookDto);
        if (oldUpdatedBook == null)
        {
            return NotFound();
        }
        return Ok(oldUpdatedBook);
    }

    [HttpPost]
    public async Task<ActionResult<ResponseDetailedBookDto>> PostBook(
        [FromBody] AddBookDto addBookDto
    )
    {
        var newBook = await _bookService.AddBookAsync(addBookDto);

        return Ok(newBook);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var deletedBook = await _bookService.DeleteBookByIdAsync(id);

        if (deletedBook == null)
        {
            return NotFound();
        }

        return Ok(deletedBook);
    }
}
