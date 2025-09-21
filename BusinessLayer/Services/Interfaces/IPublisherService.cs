using BusinessLayer.DTOs.PublisherDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IPublisherService
{
    Task<IEnumerable<ResponsePublisherDto>> GetAllAsync(GetManyPublishersDto getManyPublishersDto);
    Task<ResponseDetailedPublisherDto> AddPublisherAsync(AddPublisherDto addPublisherDto);
    Task<ResponseDetailedPublisherDto?> UpdatePublisherAsync(UpdatePublisherDto updatePublisherDto);
    Task<ResponseDetailedPublisherDto?> DeletePublisherByIdAsync(int id);
    Task<ResponseDetailedPublisherDto?> GetPublisherByIdAsync(int id);
    Task<T?> GetPublisherByIdAsAsync<T>(int id);
}
