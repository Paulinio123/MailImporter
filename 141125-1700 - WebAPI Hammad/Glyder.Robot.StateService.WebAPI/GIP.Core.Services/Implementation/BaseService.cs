using AutoMapper;

namespace GIP.Core.Services.Implementation
{
    public class BaseService
    {
        protected readonly IMapper Mapper;

        protected BaseService(IMapper mapper)
        {
            Mapper = mapper;
        }
    }
}
