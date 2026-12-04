using GymSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configs
{
    public class SessionConfigs : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDate()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionCap", "Capacity between 1 and 25");
                t.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");
            });

            builder.HasOne(x => x.Trainer).WithMany(x => x.Sessions).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
