using AutoMapper;

namespace BusinessLayer.Mappers;

public class CommonProfile : Profile
{
    public CommonProfile()
    {
        CreateMap<int?, int>().ConvertUsing((src, dest) => src ?? dest);
        CreateMap<string?, string>().ConvertUsing((src, dest) => src ?? dest);
    }
}
