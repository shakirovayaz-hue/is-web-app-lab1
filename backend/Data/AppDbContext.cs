using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Request> Requests { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Request>()
            .HasCheckConstraint("CK_requests_status", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");

        modelBuilder.Entity<Request>()
            .HasIndex(r => r.Status)
            .HasDatabaseName("requests_status_idx");

        modelBuilder.Entity<Request>()
            .HasIndex(r => r.CarId)
            .HasDatabaseName("requests_car_id_idx");

        modelBuilder.Entity<Request>()
            .HasIndex(r => r.CreatedAt)
            .HasDatabaseName("requests_created_at_idx");

        modelBuilder.Entity<Request>()
            .HasOne(r => r.Car)
            .WithMany(c => c.Requests)
            .HasForeignKey(r => r.CarId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Request>()
            .HasOne(r => r.CreatedByUser)
            .WithMany(u => u.CreatedRequests)
            .HasForeignKey(r => r.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Request>()
            .HasOne(r => r.AssigneeUser)
            .WithMany(u => u.AssignedRequests)
            .HasForeignKey(r => r.AssigneeUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}