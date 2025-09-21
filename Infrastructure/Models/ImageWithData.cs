using DataAccessLayer.Entities;

namespace Infrastructure.Models;

public class ImageWithData : Image
{
    public byte[] Data { get; set; }
}
