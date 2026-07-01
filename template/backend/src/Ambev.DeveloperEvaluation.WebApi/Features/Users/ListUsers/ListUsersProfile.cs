using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;


namespace Ambev.DeveloperEvaluation.WebApi.Features.Users.ListUsers
{
    public class ListUsersProfile : Profile
    {
        public ListUsersProfile()
        {
            CreateMap<ListUsersRequest, ListUsersCommand>();
            CreateMap<ListUsersResult, ListUsersResponse>();
        }
    }
}
