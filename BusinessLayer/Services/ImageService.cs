using AutoMapper;
using BusinessLayer.DTOs.ImageDTOs;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Entities;
using Infrastructure.Models;
using Infrastructure.UnitOfWork;

namespace BusinessLayer.Services;

public class ImageService : AbstractService, IImageService
{
    public ImageService(IUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper) { }

    public async Task<ResponseImageDto> SaveSingleImageAsync(byte[] data)
    {
        var imageName = $"{Guid.NewGuid()
                               .ToString()}.jpg";
        var newImage = new Image() { FilePath = imageName };

        var newImageWithData = _mapper.Map<ImageWithData>(newImage);
        newImageWithData.Data = data;

        _unitOfWork.ImageRepository.AddToDbAndBuffer(newImage, newImageWithData);

        await _unitOfWork.CommitWithFileSystemChangesAsync();

        var responseImage = _mapper.Map<ResponseImageDto>(newImage);
        return responseImage;
    }

    public async Task<ResponseImageDto?> LoadImageDataByIdAsync(int id)
    {
        var image = await _unitOfWork.ImageRepository.GetById(id);
        if (image == null)
        {
            return null;
        }

        var imageData = await _unitOfWork.ImageRepository.LoadImageDataFromPathAsync(
            image.FilePath
        );
        if (imageData == null)
        {
            return null;
        }

        var responseImage = _mapper.Map<ResponseImageDto>(image);

        return responseImage;
    }

    public async Task<ResponseImageDto?> DeleteImageByIdAsync(int id)
    {
        var imageToDelete = await _unitOfWork.ImageRepository.GetById(id);

        if (imageToDelete == null)
        {
            return null;
        }
        var imageData = await _unitOfWork.ImageRepository.LoadImageDataFromPathAsync(
            imageToDelete.FilePath
        );

        _unitOfWork.ImageRepository.Delete(imageToDelete);
        await _unitOfWork.CommitWithFileSystemChangesAsync();

        var responseImage = _mapper.Map<ResponseImageDto>(imageToDelete);

        return responseImage;
    }
}
