using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Users;

public class GetUserMapper : Profile
{
    public GetUserMapper()
    {
        CreateMap<GetUserCommand, User>();
        CreateMap<User, GetUserResult>();
    }
}
