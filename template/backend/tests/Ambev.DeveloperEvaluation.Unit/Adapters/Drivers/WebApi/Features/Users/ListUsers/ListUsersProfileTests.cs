using Ambev.DeveloperEvaluation.Application.Commands.Users;
using Ambev.DeveloperEvaluation.Application.Results.Users;
using Ambev.DeveloperEvaluation.WebApi.Features.Users.ListUsers;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Users.ListUsers
{
    public class ListUsersProfileTests
    {
        private readonly IMapper _mapper;

        public ListUsersProfileTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<ListUsersProfile>();
            });

            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_ListUsersRequest_To_ListUsersCommand()
        {
            var request = new ListUsersRequest { Id = Guid.NewGuid() };

            var command = _mapper.Map<ListUsersCommand>(request);

            Assert.NotNull(command);
        }

        [Fact]
        public void Should_Map_ListUsersResult_To_ListUsersResponse()
        {
            var result = new ListUsersResult
            {
                Id = Guid.NewGuid(),
                Username = "user",
                Email = "user@mail.com"
            };

            var response = _mapper.Map<ListUsersResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Username, response.Username);
            Assert.Equal(result.Email, response.Email);
        }
    }
}