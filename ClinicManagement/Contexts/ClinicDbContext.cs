using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicManagement.Contexts
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            : base(options)
        {
        }

        public DbSet<Clinic> Clinics => Set<Clinic>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        #region DbSets
        public DbSet<Clinic> Clinic{ get; set; }
        #endregion
    }
}