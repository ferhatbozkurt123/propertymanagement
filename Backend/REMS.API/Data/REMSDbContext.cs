using Microsoft.EntityFrameworkCore;
using REMS.API.Models;
using NetTopologySuite.Geometries;

namespace REMS.API.Data
{
    public class REMSDbContext : DbContext
    {
        public REMSDbContext(DbContextOptions<REMSDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<Models.Geometry> Geometries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Role).HasConversion<string>();
            });

            // Property configuration
            modelBuilder.Entity<Property>(entity =>
            {
                entity.HasIndex(e => new { e.ParcelNumber, e.LotNumber });
                entity.Property(e => e.PropertyType).HasConversion<string>();
                entity.Property(e => e.Coordinates).HasColumnType("geometry");
                
                entity.HasOne(e => e.User)
                    .WithMany(e => e.Properties)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Log configuration
            modelBuilder.Entity<Log>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany(e => e.Logs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Geometry configuration
            modelBuilder.Entity<Models.Geometry>(entity =>
            {
                entity.Property(e => e.Shape).HasColumnType("geometry");
            });
        }
    }
}
