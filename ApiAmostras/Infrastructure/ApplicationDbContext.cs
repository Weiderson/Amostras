using Amostras.Shared;
using ApiAmostras.Domain.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace ApiAmostras.Infrastructure
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Amostra> Amostras { get; set; } = null!;
        public DbSet<Status> Status { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<ApplicationUser>().HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("EmailIndex")
                .IsUnique()
                .HasFilter("[NormalizedEmail] IS NOT NULL");
            modelBuilder.Entity<Amostra>().Property(a => a.Codigo).UseCollation(SqlServerErrors.SearchCollation);
            modelBuilder.Entity<Amostra>().HasIndex(a => a.Codigo).IsUnique();
            modelBuilder.Entity<Status>().Property(s => s.Descricao).UseCollation(SqlServerErrors.SearchCollation);
            modelBuilder.Entity<Status>().HasIndex(s => s.Descricao).IsUnique();
            modelBuilder.Entity<Amostra>()
                .HasOne<Status>()
                .WithMany()
                .HasForeignKey(a => a.StatusId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
