using AutoMapper;
using GIP.Core.DataModels.Entities;
using GIP.Core.Services.Models;
using GIP.Core.ViewModels;
using GIP.Core.ViewModels.Dto;

namespace GIP.Core.Services
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Task mappings
            CreateMap<Task, AddTaskResponse>();
            CreateMap<Task, GetTaskResponse>();
            CreateMap<Task, GetTaskSimpleResponse>();
            CreateMap<Task, GetTaskXmlResponse>();
            CreateMap<Task, GetTaskInternalXmlResponse>();

            // Check mappings
            CreateMap<Check, CheckResponse>();

            // User mappings
            CreateMap<UserDto, AuthenticateInput>();
            CreateMap<UserDto, User>()
                .ForMember(d => d.PasswordHash, opt => opt.Ignore())
                .ForMember(d => d.PasswordSalt, opt => opt.Ignore());
            CreateMap<User, UserDto>();
        }
    }
}

