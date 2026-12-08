using Amostras.Shared;
using AppAmostras.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppAmostras.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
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
                .HasOne(p => p.Status)
                .WithMany(b => b.Amostras)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired()
                .HasForeignKey(p => p.StatusId);
        }
    }
}
