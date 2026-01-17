using EduKate.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduKate.Configurations
{
    public class CourseConfigiration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(256);
            builder.Property(p => p.ImageUrl).IsRequired().HasMaxLength(512);
            builder.Property(p => p.Rating).IsRequired();
            builder.ToTable(opt =>
            {
                opt.HasCheckConstraint("CK_Rating", "Rating>0 AND Rating<=5");
            });

            builder.HasOne(x => x.Teacher).WithMany(x => x.Courses).HasForeignKey(x => x.TeacherId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);


        }
    }
}
