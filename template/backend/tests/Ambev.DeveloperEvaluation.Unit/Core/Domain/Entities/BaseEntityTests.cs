using Ambev.DeveloperEvaluation.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Entities
{
    public class BaseEntityTests
    {
        [Fact]
        public void CompareTo_Should_Return_Positive_When_Other_Is_Null()
        {
            var entity = new TestEntity { Id = Guid.NewGuid() };
            entity.CompareTo(null).Should().Be(1);
        }

        [Fact]
        public void CompareTo_Should_Compare_By_Id()
        {
            var id1 = Guid.NewGuid();
            var id2 = Guid.NewGuid();
            var entity1 = new TestEntity { Id = id1 };
            var entity2 = new TestEntity { Id = id2 };

            var result = entity1.CompareTo(entity2);
            result.Should().NotBe(0);
        }

        [Fact]
        public void CompareTo_Should_Return_Zero_When_Same_Id()
        {
            var id = Guid.NewGuid();
            var entity1 = new TestEntity { Id = id };
            var entity2 = new TestEntity { Id = id };

            entity1.CompareTo(entity2).Should().Be(0);
        }

        [Fact]
        public void Id_Should_Be_Settable()
        {
            var entity = new TestEntity();
            var id = Guid.NewGuid();
            entity.Id = id;
            entity.Id.Should().Be(id);
        }

        private class TestEntity : BaseEntity { }
    }
}
