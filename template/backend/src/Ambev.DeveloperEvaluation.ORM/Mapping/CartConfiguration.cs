using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ambev.DeveloperEvaluation.ORM.Mapping
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.CartDate)
                .IsRequired();

            builder.Property(s => s.TotalAmount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(s => s.QuantityOfProducts)
                .IsRequired();

            builder.Property(s => s.Discount)
                .HasColumnType("decimal(18,2)");

            builder.Property(s => s.DiscountTotalValue)
                .HasColumnType("decimal(18,2)");

            builder.Property(s => s.OriginalTotalValue)
                .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Status)
                .IsRequired();

            builder.HasOne(s => s.Product)
                .WithMany() 
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Branch)
                .WithMany()
                .HasForeignKey(s => s.BranchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
