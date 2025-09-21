using DataAccessLayer.Entities;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ImageRepository
{
    private readonly string _parentPath;
    private readonly DbSet<Image> _imagesDbSet;
    private readonly List<ImageWithData> _buffer = new();
    private readonly List<Image> _imagesToDelete = new();

    public ImageRepository(string parentPath, DbSet<Image> imagesDbSet)
    {
        _parentPath = parentPath;
        _imagesDbSet = imagesDbSet;
    }

    public void AddToDb(Image image)
    {
        _imagesDbSet.Add(image);
    }

    public void AddToBuffer(ImageWithData imageWithData)
    {
        _buffer.Add(imageWithData);
    }

    public void AddToDbAndBuffer(Image image, ImageWithData imageWithData)
    {
        AddToDb(image);
        AddToBuffer(imageWithData);
    }

    public void Delete(Image image)
    {
        _buffer.RemoveAll(i => i.Id == image.Id);
        _imagesToDelete.Add(image);
        _imagesDbSet.Remove(image);
    }

    public async Task<Image?> GetById(int id)
    {
        return await _imagesDbSet.FindAsync(id);
    }

    public IQueryable<Image> GetAll()
    {
        return _imagesDbSet.AsQueryable();
    }

    public async Task SaveChangesAsync()
    {
        if (!Directory.Exists(_parentPath))
        {
            Directory.CreateDirectory(_parentPath);
        }

        foreach (var image in _buffer)
        {
            var filePath = Path.Combine(_parentPath, image.FilePath);

            if (!File.Exists(filePath))
            {
                try
                {
                    await File.WriteAllBytesAsync(filePath, image.Data);
                }
                catch (Exception e)
                {
                    throw new IOException(
                        $"Error saving image {image.Id} to {filePath}: {e.Message}"
                    );
                }
            }
        }

        foreach (var imageToDelete in _imagesToDelete)
        {
            var localFilePath = Path.Combine(_parentPath, imageToDelete.FilePath);

            if (File.Exists(localFilePath))
            {
                File.Delete(localFilePath);
            }
        }

        _imagesToDelete.Clear();
        _buffer.Clear();
    }

    public async Task<byte[]?> LoadImageDataFromPathAsync(string filePath)
    {
        var localFilePath = Path.Combine(_parentPath, filePath);
        if (!File.Exists(localFilePath))
        {
            return null;
        }
        var data = await File.ReadAllBytesAsync(localFilePath);
        return data;
    }
}
