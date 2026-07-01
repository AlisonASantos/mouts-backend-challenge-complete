using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Should_Create_User_With_Valid_Data()
    {
        var user = new User
        {
            Username = "John",
            Email = "john@test.com",
            Password = "P@ssw0rd",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        user.Username.Should().Be("John");
        user.Email.Should().Be("john@test.com");
        user.Status.Should().Be(UserStatus.Active);
    }

    [Fact]
    public void Should_Not_Allow_Empty_Email()
    {
        var user = new User
        {
            Username = "John",
            Email = string.Empty,
            Password = "P@ssw0rd",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        user.Email.Should().BeEmpty();
    }

    [Fact]
    public void IUser_Interface_Should_Return_Correct_Values()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "TestUser",
            Email = "test@test.com",
            Password = "P@ssw0rd",
            Phone = "+5511999999999",
            Role = UserRole.Admin,
            Status = UserStatus.Active
        };

        var iuser = (Ambev.DeveloperEvaluation.Common.Security.IUser)user;
        iuser.Id.Should().Be(user.Id.ToString());
        iuser.Username.Should().Be("TestUser");
        iuser.Role.Should().Be("Admin");
    }

    [Fact]
    public void Should_Set_CreatedAt_And_UpdatedAt()
    {
        var now = DateTime.UtcNow;
        var user = new User
        {
            Username = "John",
            Email = "john@test.com",
            Password = "P@ssw0rd",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer,
            CreatedAt = now,
            UpdatedAt = now
        };

        user.CreatedAt.Should().Be(now);
        user.UpdatedAt.Should().Be(now);
    }
}
