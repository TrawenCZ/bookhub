using BusinessLayer.DTOs.ImageDTOs;

namespace BusinessLayer.Services.Interfaces;

public interface IImageService
{
    Task<ResponseImageDto> SaveSingleImageAsync(byte[] data);
    Task<ResponseImageDto?> LoadImageDataByIdAsync(int id);
    Task<ResponseImageDto?> DeleteImageByIdAsync(int id);
}
