using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Unimar.Tcc.Domain.Entities;
using Unimar.Tcc.Infra.CrossCutting.NotificationPattern.DTOs;

namespace Unimar.Tcc.Infra.Data.Context
{
    public class TccContext(DbContextOptions<TccContext> options) : DbContext(options)
    {
        public DbSet<Professor> ProfessorSet { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Enum>().HaveConversion<string>();
            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Ignore<Notification>();

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
