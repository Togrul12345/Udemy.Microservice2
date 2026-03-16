using Microservice.Catalog.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.EntityFrameworkCore.Extensions;
using System.Reflection.Emit;

namespace Microservice.Catalog.Repository
{
    public class CourseEntityConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToCollection("Courses");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedNever();
            builder.Property(a => a.Name).HasElementName("name").IsRequired().HasMaxLength(100);
            builder.Property(a => a.Description).HasElementName("description").IsRequired().HasMaxLength(500);
            builder.Property(a => a.Price).HasElementName("price").IsRequired();
            builder.Property(a => a.Picture).HasElementName("picture");
            builder.Property(a => a.UserId).HasElementName("userId").IsRequired();
            builder.Property(a => a.CategoryId).HasElementName("categoryId").IsRequired();


            builder.OwnsOne(c => c.Feature, f =>
            {
                f.HasElementName("feature");
                f.Property(f => f.Duration).HasElementName("duration").IsRequired();
                f.Property(f => f.Rating).HasElementName("rating").IsRequired().HasMaxLength(50);
                f.Property(f => f.EducatorFullName).HasElementName("educatorfullname").IsRequired().HasMaxLength(100);
            });
        }
    }
}
