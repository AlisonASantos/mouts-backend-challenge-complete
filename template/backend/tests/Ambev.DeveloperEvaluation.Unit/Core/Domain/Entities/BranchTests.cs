using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{

    public class BranchTests
    {
        [Fact]
        public void Should_Create_Branch_With_Valid_Data()
        {
            var branch = new Branch
            {
                Name = "Main Branch",
                Address = "123 Street",
                City = "City",
                State = "State",
                Cnpj = "12345678901234",
                Company = new Company { Name = "Company", Cnpj = "12345678901234", SocialReason = "Reason" }
            };

            branch.Name.Should().Be("Main Branch");
            branch.Company.Name.Should().Be("Company");
        }
    }
}
