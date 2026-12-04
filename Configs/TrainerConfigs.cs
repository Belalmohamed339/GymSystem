using GymSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configs
{
    public class TrainerConfigs:GymuserConfigs<Trainer>,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)

        {
            base.Configure(builder);
            builder.Property(x => x.HireDate).HasDefaultValueSql("GETDate()");
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDate()");

        }
    }
}
