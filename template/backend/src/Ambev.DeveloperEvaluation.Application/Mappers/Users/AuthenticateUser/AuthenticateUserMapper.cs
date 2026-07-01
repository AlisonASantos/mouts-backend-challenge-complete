using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Results.Users.AuthenticateUser;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Users.AuthenticateUser;

public sealed class AuthenticateUserMapper : Profile
{
    public AuthenticateUserMapper()
    {
        CreateMap<User, AuthenticateUserResult>()
            .ForMember(dest => dest.Token, opt => opt.Ignore())
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
    }
}
