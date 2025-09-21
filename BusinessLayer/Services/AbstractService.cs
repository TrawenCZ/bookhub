using AutoMapper;
using Infrastructure.UnitOfWork;

namespace BusinessLayer.Services;

public abstract class AbstractService
{
    protected readonly IUnitOfWork _unitOfWork;
    protected readonly IMapper _mapper;

    protected AbstractService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
}
