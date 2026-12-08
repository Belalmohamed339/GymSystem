using GymSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configs
{
    public class PlanConfigs : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDate()");

            builder.ToTable(t => {
                t.HasCheckConstraint("DurationDays", "DurationDays between 1 and 365");
            });
            builder.Property(p=>p.Price).HasPrecision(18, 2);
        }
    }
}
