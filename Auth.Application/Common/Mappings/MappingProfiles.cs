using Auth.Application.User.Command.CreateAccount;
using Auth.Domain.Entities;
using Todo.Libraries.Models;

namespace Auth.Application.Common.Mappings
{
    internal sealed class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<ApplicationUser, UserDto>()
                .ReverseMap();

            CreateMap<CreateAccountCommand, ApplicationUser>()
                .IncludeBase<UserDto, ApplicationUser>()
                .ForMember(dest => dest.UserName, o => o.MapFrom(src => src.Email))
                .ReverseMap().ForMember(dest => dest.Password, o => o.Ignore());
        }
    }
}
