using AutoMapper;
using BusinessLayer.DTOs.PublisherDTOs;
using BusinessLayer.Services.Interfaces;
using BusinessLayer.Utils;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class PublisherService : IPublisherService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PublisherService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ResponsePublisherDto>> GetAllAsync(
        GetManyPublishersDto getManyPublishersDto
    )
    {
        var result = await _unitOfWork
            .PublisherRepository.GetQueryableAsNoTracking()
            .MemberHasCommonId(getManyPublishersDto.BookIds, a => a.BooksPublished)
            .HandlePaging(getManyPublishersDto)
            .ToListAsync();
        return result.Select(a => _mapper.Map<ResponsePublisherDto>(a));
    }

    public async Task<ResponseDetailedPublisherDto> AddPublisherAsync(
        AddPublisherDto addPublisherDto
    )
    {
        var newPublisher = _mapper.Map<Publisher>(addPublisherDto);
        _unitOfWork.SetManyUnchangedState(newPublisher.BooksPublished);
        _unitOfWork.PublisherRepository.Add(newPublisher);

        await _unitOfWork.CommitAsync();
        return _mapper.Map<ResponseDetailedPublisherDto>(newPublisher);
    }

    public async Task<ResponseDetailedPublisherDto?> UpdatePublisherAsync(
        UpdatePublisherDto updatePublisherDto
    )
    {
        var PublisherToUpdate = await _unitOfWork.PublisherRepository.GetByIdAsync(
            updatePublisherDto.Id
        );

        if (PublisherToUpdate == null)
            return null;

        PublisherToUpdate = _mapper.Map(updatePublisherDto, PublisherToUpdate);
        _unitOfWork.SetManyUnchangedState(PublisherToUpdate.BooksPublished);

        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseDetailedPublisherDto>(PublisherToUpdate);
    }

    public async Task<T?> GetPublisherByIdAsAsync<T>(int id)
    {
        var publisher = await _unitOfWork.PublisherRepository.GetByIdAsync(id);
        return publisher is null ? default : _mapper.Map<T>(publisher);
    }

    public async Task<ResponseDetailedPublisherDto?> DeletePublisherByIdAsync(int id)
    {
        var PublisherToDelete = await _unitOfWork.PublisherRepository.GetByIdAsync(id);

        if (PublisherToDelete == null)
            return null;

        _unitOfWork.PublisherRepository.MarkAsDeleted(PublisherToDelete);
        await _unitOfWork.CommitAsync();

        return _mapper.Map<ResponseDetailedPublisherDto>(PublisherToDelete);
    }

    public async Task<ResponseDetailedPublisherDto?> GetPublisherByIdAsync(int id)
    {
        var Publisher = await _unitOfWork.PublisherRepository.GetByIdAsync(id);
        return Publisher is null ? null : _mapper.Map<ResponseDetailedPublisherDto>(Publisher);
    }
}
