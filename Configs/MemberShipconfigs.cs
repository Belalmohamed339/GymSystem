using GymSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configs
{
    public class MemberShipconfigs : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(x => x.ID);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDate()");
        }
    }
}
