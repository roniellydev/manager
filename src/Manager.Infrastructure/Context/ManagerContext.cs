using System.ComponentModel;
using Manager.Domain.Entities;
using Manager.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Manager.Infrastructure.Context
{
    public class ManagerContext : DbContext
    {
        public ManagerContext(){}

        public ManagerContext(DbContextOptions<ManagerContext> options) : base(options)
        {}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseAzureSql(@"Data Source=DESKTOP-I3IRLUG;Initial Catalog=Manager;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False;");
        }

        public virtual DbSet<User> Users { get; set; }

        protected void OModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new UserMap());
        }
    }
}