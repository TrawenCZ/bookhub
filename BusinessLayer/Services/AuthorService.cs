using AutoMapper;
using BusinessLayer.DTOs.AuthorDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class AuthorService : IAuthorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AuthorService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResponseAuthorDto>> GetAllAsync(
        GetManyAuthorsDto getManyAuthorsDto
    )
    {
        var result = await _unitOfWork
            .AuthorRepository.GetQueryableAsNoTracking()
            .MemberHasCommonId(getManyAuthorsDto.BookIds, a => a.BooksWritten)
            .HandlePaging(getManyAuthorsDto)
            .ToListAsync();
        return result.Select(a => _mapper.Map<ResponseAuthorDto>(a));
    }

    public async Task<ResponseDetailedAuthorDto> AddAuthorAsync(AddAuthorDto addAuthorDto)
    {
        var newAuthor = _mapper.Map<Author>(addAuthorDto);
        _unitOfWork.SetManyUnchangedState(newAuthor.BooksWritten);
        _unitOfWork.AuthorRepository.Add(newAuthor);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseDetailedAuthorDto>(newAuthor);
    }

    public async Task<ResponseDetailedAuthorDto?> UpdateAuthorAsync(UpdateAuthorDto updateAuthorDto)
    {
        var authorToUpdate = await _unitOfWork.AuthorRepository.GetByIdAsync(updateAuthorDto.Id);

        if (authorToUpdate == null)
            return null;

        authorToUpdate = _mapper.Map(updateAuthorDto, authorToUpdate);
        _unitOfWork.SetManyUnchangedState(authorToUpdate.BooksWritten);

        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseDetailedAuthorDto>(authorToUpdate);
    }

    public async Task<ResponseDetailedAuthorDto?> DeleteAuthorByIdAsync(int id)
    {
        var authorToDelete = await _unitOfWork.AuthorRepository.GetByIdAsync(id);

        if (authorToDelete == null)
            return null;

        _unitOfWork.AuthorRepository.MarkAsDeleted(authorToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseDetailedAuthorDto>(authorToDelete);
    }

    public async Task<ResponseDetailedAuthorDto?> GetAuthorByIdAsync(int id)
    {
        var author = await _unitOfWork.AuthorRepository.GetByIdAsync(id);
        return author is null ? null : _mapper.Map<ResponseDetailedAuthorDto>(author);
    }

    public async Task<T?> GetGenreByIdAsAsync<T>(int id)
    {
        var author = await _unitOfWork.AuthorRepository.GetByIdAsync(id);
        return author is null ? default : _mapper.Map<T>(author);
    }
}
