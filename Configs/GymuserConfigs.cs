using GymSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configs
{
    public class GymuserConfigs<T> : IEntityTypeConfiguration<T> where T : Gymuser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("Varchar").HasMaxLength(50);
            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();
            builder.ComplexProperty(x => x.address);
           

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Check Email", "Email Like '_%@_%._%'");
                t.HasCheckConstraint("CheckPhonenumber",
                                        "Len(Phone)=11 And (Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%')");

            });

        }
    }
}
