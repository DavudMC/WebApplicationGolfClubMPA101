using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplicationGolfClubMPA101.Models;

namespace WebApplicationGolfClubMPA101.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.Property(x => x.ImagePath).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.Description).IsRequired(false).HasMaxLength(1024);
            builder.Property(x => x.Location).IsRequired().HasMaxLength(512);
            builder.Property(x => x.Date).IsRequired();
            builder.Property(x => x.Price).IsRequired().HasPrecision(10,2);
            builder.Property(x => x.CategoryId).IsRequired();

            builder.ToTable(x => x.HasCheckConstraint("CK_Event_Price", "[Price]>0"));
        }
    }
}
