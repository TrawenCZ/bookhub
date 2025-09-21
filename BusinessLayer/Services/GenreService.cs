using AutoMapper;
using BusinessLayer.DTOs.GenreDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class GenreService : AbstractService, IGenreService
{
    public GenreService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<IEnumerable<ResponseGenreDto>> GetAllAsync(GetManyGenresDto getManyGenresDto)
    {
        var result = await _unitOfWork
            .GenreRepository.GetQueryableAsNoTracking()
            .HandlePaging(getManyGenresDto)
            .ToListAsync();
        return result.Select(g => _mapper.Map<ResponseGenreDto>(g));
    }

    public async Task<ResponseGenreDto> AddGenreAsync(AddGenreDto addGenreDto)
    {
        var newGenre = _mapper.Map<Genre>(addGenreDto);
        _unitOfWork.GenreRepository.Add(newGenre);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseGenreDto>(newGenre);
    }

    public async Task<ResponseGenreDto?> UpdateGenreAsync(UpdateGenreDto updateGenreDto)
    {
        var genreToUpdate = await _unitOfWork.GenreRepository.GetByIdAsync(updateGenreDto.Id);

        if (genreToUpdate == null)
        {
            return null;
        }

        genreToUpdate = _mapper.Map(updateGenreDto, genreToUpdate);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseGenreDto>(genreToUpdate);
    }

    public async Task<ResponseGenreDto?> GetGenreByIdAsync(int id)
    {
        var genre = await _unitOfWork.GenreRepository.GetByIdAsync(id);

        return genre == null ? null : _mapper.Map<ResponseGenreDto>(genre);
    }

    public async Task<T?> GetGenreByIdAsAsync<T>(int id)
    {
        var genre = await _unitOfWork.GenreRepository.GetByIdAsync(id);
        return genre is null ? default : _mapper.Map<T>(genre);
    }

    public async Task<ResponseGenreDto?> DeleteGenreByIdAsync(int id)
    {
        var genreToDelete = await _unitOfWork.GenreRepository.GetByIdAsync(id);

        if (genreToDelete == null)
        {
            return null;
        }

        _unitOfWork.GenreRepository.MarkAsDeleted(genreToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseGenreDto>(genreToDelete);
    }

    public async Task<bool> GenreExistsByIdAsync(int id)
    {
        return await _unitOfWork.GenreRepository.ExistsByIdAsync(id);
    }
}
