using Digitalgatepass.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Digitalgatepass.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<OfficeStaff> OfficeStaffs { get; set; }
        public DbSet<OfficeUser> OfficeUsers { get; set; }
        public DbSet<PermissionReq> PermissionReqs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OfficeUser>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BioId).IsRequired();

                entity
                    .HasOne(e => e.Manager)
                    .WithMany()
                    .HasForeignKey(e => e.ManagerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder
                .Entity<OfficeUser>()
                .HasMany(o => o.PermissionRequests)
                .WithOne(p => p.OfficeUser)
                .HasForeignKey(p => p.OfficeUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OfficeUser>(entity =>
            {
                entity.Property(e => e.PhotoBlob).HasColumnType("BLOB"); // This maps the Photo property to BLOB in Oracle
            });

            modelBuilder
                .Entity<OfficeStaff>()
                .HasData(
                    new OfficeStaff
                    {
                        Id = 1,
                        UserName = "admin",
                        Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                        Email = "admin@example.com",
                        Role = "Admin",
                        Department = "Administration",
                    }
                );
        }
    }
}
