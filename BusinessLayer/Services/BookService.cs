using AutoMapper;
using BusinessLayer.DTOs.BookDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class BookService : AbstractService, IBookService
{
    public BookService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<IEnumerable<ResponseBookDto>> GetAllAsync(GetManyBooksDto getManyBooksDto)
    {
        var result = await _unitOfWork
            .BookRepository.GetQueryableAsNoTracking()
            .Where(b => b.Price >= getManyBooksDto.PriceFrom && b.Price <= getManyBooksDto.PriceTo)
            .Where(b =>
                getManyBooksDto.PublisherId == null || getManyBooksDto.PublisherId == b.PublisherId
            )
            .MemberHasCommonId(getManyBooksDto.GenreIds, b => b.Genres)
            .MemberHasCommonId(getManyBooksDto.AuthorIds, b => b.Authors)
            .HandlePaging(getManyBooksDto)
            .ToListAsync();
        return result.Select(b => _mapper.Map<ResponseBookDto>(b));
    }

    public async Task<ResponseDetailedBookDto> AddBookAsync(AddBookDto addBookDto)
    {
        var newBook = _mapper.Map<Book>(addBookDto);
        _unitOfWork.SetManyUnchangedState(newBook.Authors, newBook.Genres, newBook.Images);
        _unitOfWork.BookRepository.Add(newBook);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseDetailedBookDto>(newBook);
    }

    public async Task<ResponseDetailedBookDto?> UpdateBookAsync(UpdateBookDto updateBookDto)
    {
        var bookToUpdate = await _unitOfWork.BookRepository.GetByIdAsync(updateBookDto.Id);

        if (bookToUpdate == null)
        {
            return null;
        }

        bookToUpdate = _mapper.Map(updateBookDto, bookToUpdate);
        _unitOfWork.SetManyUnchangedState(
            bookToUpdate.Authors,
            bookToUpdate.Genres,
            bookToUpdate.Images
        );

        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseDetailedBookDto>(bookToUpdate);
    }

    public async Task<ResponseDetailedBookDto?> GetBookByIdAsync(int id)
    {
        var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
        return book is null ? null : _mapper.Map<ResponseDetailedBookDto>(book);
    }

    public async Task<T?> GetBookByIdAsAsync<T>(int id)
    {
        var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
        return book is null ? default : _mapper.Map<T>(book);
    }

    public async Task<ResponseBookDto?> DeleteBookByIdAsync(int id)
    {
        var bookToDelete = await _unitOfWork.BookRepository.GetByIdAsync(id);
        if (bookToDelete == null)
        {
            return null;
        }

        _unitOfWork.BookRepository.MarkAsDeleted(bookToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseBookDto>(bookToDelete);
    }

    public async Task<bool> BookExistsByIdAsync(int id)
    {
        return await _unitOfWork.BookRepository.ExistsByIdAsync(id);
    }
}
