using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Microservice.Discount.Repository
{
    public class DiscountConfiguration : IEntityTypeConfiguration<Discount.Features.Discounts.Discount>
    {
        public void Configure(EntityTypeBuilder<Features.Discounts.Discount> builder)
        {
            builder.ToCollection("Discounts");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedNever();
            builder.Property(a => a.Rate).HasElementName("rate").IsRequired();
            builder.Property(a => a.Code).HasElementName("code").IsRequired().HasMaxLength(50);
            builder.Property(a=>a.Created).HasElementName("created").IsRequired();
            builder.Property(a => a.Expired).HasElementName("expired").IsRequired();
            builder.Property(a => a.Updated).HasElementName("updated").IsRequired(false);
        }
    }
}
