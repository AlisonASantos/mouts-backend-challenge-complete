using AutoMapper;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Application.Results.Users;

namespace Ambev.DeveloperEvaluation.Application.Mappers.Users;

public class ListUsersMapper : Profile
{
    public ListUsersMapper()
    {
        CreateMap<User, ListUsersResult>().ReverseMap();
    }
}
