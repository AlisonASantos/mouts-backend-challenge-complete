using Ambev.DeveloperEvaluation.WebApi.Common;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Common
{
    public class PaginatedListTests
    {
        [Fact]
        public void Should_Create_With_Correct_Properties()
        {
            var items = new List<string> { "a", "b", "c" };
            var list = new PaginatedList<string>(items, 10, 2, 3);

            list.CurrentPage.Should().Be(2);
            list.TotalPages.Should().Be(4);
            list.PageSize.Should().Be(3);
            list.TotalCount.Should().Be(10);
            list.Should().HaveCount(3);
        }

        [Fact]
        public void HasPrevious_Should_Be_True_When_Not_First_Page()
        {
            var list = new PaginatedList<string>(new List<string>(), 10, 2, 5);
            list.HasPrevious.Should().BeTrue();
        }

        [Fact]
        public void HasPrevious_Should_Be_False_When_First_Page()
        {
            var list = new PaginatedList<string>(new List<string>(), 10, 1, 5);
            list.HasPrevious.Should().BeFalse();
        }

        [Fact]
        public void HasNext_Should_Be_True_When_Not_Last_Page()
        {
            var list = new PaginatedList<string>(new List<string>(), 10, 1, 5);
            list.HasNext.Should().BeTrue();
        }

        [Fact]
        public void HasNext_Should_Be_False_When_Last_Page()
        {
            var list = new PaginatedList<string>(new List<string>(), 10, 2, 5);
            list.HasNext.Should().BeFalse();
        }

        [Fact]
        public void PaginatedResponse_Should_Set_Properties()
        {
            var response = new PaginatedResponse<string>
            {
                Data = new PaginatedList<string>(new List<string> { "x" }, 1, 1, 10),
                CurrentPage = 1,
                TotalPages = 1,
                TotalCount = 1,
                Success = true
            };

            response.CurrentPage.Should().Be(1);
            response.TotalPages.Should().Be(1);
            response.TotalCount.Should().Be(1);
            response.Success.Should().BeTrue();
        }
    }
}
