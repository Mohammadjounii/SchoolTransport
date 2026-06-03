using Microsoft.EntityFrameworkCore;
using SchoolTransport.Models;
using System.Reflection.Emit;


namespace SchoolTransport.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Zone> Zones => Set<Zone>();
    public DbSet<Stop> Stops => Set<Stop>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<RouteStop> RouteStops => Set<RouteStop>();
    public DbSet<Bus> Buses => Set<Bus>();
    public DbSet<BusRouteAssignment> BusRouteAssignments => Set<BusRouteAssignment>();
    public DbSet<ZoneRoute> ZoneRoutes => Set<ZoneRoute>();
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Zone ----------
        modelBuilder.Entity<Zone>(b =>
        {
            b.HasIndex(z => z.Name).IsUnique().HasFilter("[DeletedAt] IS NULL");
        });

        // ---------- ZoneRoute (many-to-many join) ----------
        modelBuilder.Entity<ZoneRoute>(b =>
        {
            b.HasKey(zr => new { zr.ZoneId, zr.RouteId });

            b.HasOne(zr => zr.Zone)
             .WithMany(z => z.ZoneRoutes)
             .HasForeignKey(zr => zr.ZoneId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(zr => zr.Route)
             .WithMany()
             .HasForeignKey(zr => zr.RouteId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Stop ----------
        modelBuilder.Entity<Stop>(b =>
        {
            b.Property(s => s.Latitude).HasPrecision(9, 6);
            b.Property(s => s.Longitude).HasPrecision(9, 6);
        });

        // ---------- Route ----------
        modelBuilder.Entity<Route>(b =>
        {
            b.Property(r => r.Direction).HasConversion<string>().HasMaxLength(20);

            b.HasIndex(r => new { r.Name, r.Direction, r.StartTime })
             .IsUnique()
             .HasFilter("[DeletedAt] IS NULL");

            b.HasIndex(r => r.IsActive);
        });

        // ---------- RouteStop ----------
        modelBuilder.Entity<RouteStop>(b =>
        {
            b.HasOne(rs => rs.Route)
             .WithMany(r => r.RouteStops)
             .HasForeignKey(rs => rs.RouteId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(rs => rs.Stop)
             .WithMany(s => s.RouteStops)
             .HasForeignKey(rs => rs.StopId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(rs => new { rs.RouteId, rs.StopOrder })
             .IsUnique()
             .HasFilter("[DeletedAt] IS NULL");

            b.HasIndex(rs => new { rs.RouteId, rs.StopId })
             .IsUnique()
             .HasFilter("[DeletedAt] IS NULL");
        });

        // ---------- Bus ----------
        modelBuilder.Entity<Bus>(b =>
        {
            b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            b.HasIndex(x => x.PlateNumber)
             .IsUnique()
             .HasFilter("[DeletedAt] IS NULL");

            b.HasIndex(x => x.Status);
        });

        // ---------- BusRouteAssignment (THE critical table) ----------
        modelBuilder.Entity<BusRouteAssignment>(b =>
        {
            b.HasOne(a => a.Bus)
             .WithMany(x => x.BusRouteAssignments)
             .HasForeignKey(a => a.BusId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(a => a.Route)
             .WithMany(r => r.BusRouteAssignments)
             .HasForeignKey(a => a.RouteId)
             .OnDelete(DeleteBehavior.Restrict);

            // Only ONE active assignment per route at any time.
            b.HasIndex(a => a.RouteId)
             .IsUnique()
             .HasFilter("[IsActive] = 1 AND [DeletedAt] IS NULL");

            // Only ONE active assignment per bus at any time.
            b.HasIndex(a => a.BusId)
             .IsUnique()
             .HasFilter("[IsActive] = 1 AND [DeletedAt] IS NULL");

            b.HasIndex(a => a.IsActive);
        });

        // ---------- Student ----------
        modelBuilder.Entity<Student>(b =>
        {
            b.HasOne(s => s.Zone)
             .WithMany(z => z.Students)
             .HasForeignKey(s => s.ZoneId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(s => s.Route)
             .WithMany(r => r.Students)
             .HasForeignKey(s => s.RouteId)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(s => s.ZoneId);
            b.HasIndex(s => s.RouteId);
            b.HasIndex(s => s.NeedsResolution);
        });
    }

    // Automatic audit timestamps
    public override int SaveChanges()
    {
        ApplyAuditInfo();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditInfo();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyAuditInfo()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}