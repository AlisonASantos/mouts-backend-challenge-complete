using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{
    public class CompanyTests
    {
        [Fact]
        public void Should_Create_Company_With_Valid_Data()
        {
            var company = new Company
            {
                Name = "My Company",
                Cnpj = "12345678901234",
                SocialReason = "Reason"
            };

            company.Name.Should().Be("My Company");
            company.Cnpj.Should().Be("12345678901234");
            company.SocialReason.Should().Be("Reason");
        }

        [Fact]
        public void Should_Have_Empty_Branches_Initially()
        {
            var company = new Company
            {
                Name = "My Company",
                Cnpj = "12345678901234",
                SocialReason = "Reason"
            };

            company.Branches.Should().BeEmpty();
        }
    }
}
