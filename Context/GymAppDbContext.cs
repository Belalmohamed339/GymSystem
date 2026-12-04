using GymSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymSystem.Context
{
    public class GymAppDbContext : DbContext
    {
        public GymAppDbContext(DbContextOptions<GymAppDbContext> options):base(options)
        {
            
        }

        #region DBsets
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Plan> Plans { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
   

}

