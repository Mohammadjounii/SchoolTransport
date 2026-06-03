using Microsoft.EntityFrameworkCore;
using SchoolTransport.Data;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;

namespace SchoolTransport.Repositories;

public class ZoneRepository : IZoneRepository
{
    private readonly AppDbContext _db;
    public ZoneRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Zone>> GetAllAsync()
        => await _db.Zones
            .Where(z => z.DeletedAt == null)
            .Include(z => z.ZoneRoutes)
                .ThenInclude(zr => zr.Route)
            .OrderBy(z => z.Name)
            .ToListAsync();

    public Task<Zone?> GetByIdAsync(int id)
        => _db.Zones
            .Where(z => z.Id == id && z.DeletedAt == null)
            .Include(z => z.ZoneRoutes)
                .ThenInclude(zr => zr.Route)
            .FirstOrDefaultAsync();

    public Task<bool> IsNameTakenAsync(string name, int? excludeId = null)
        => _db.Zones.AnyAsync(z =>
            z.DeletedAt == null &&
            z.Name == name &&
            (excludeId == null || z.Id != excludeId));

    public Task<bool> ExistsAsync(int id)
        => _db.Zones.AnyAsync(z => z.Id == id && z.DeletedAt == null);

    public async Task<Zone> AddAsync(Zone zone)
    {
        _db.Zones.Add(zone);
        await _db.SaveChangesAsync();
        return zone;
    }

    public Task UpdateAsync(Zone zone) => _db.SaveChangesAsync();

    public async Task SetZoneRoutesAsync(int zoneId, IEnumerable<int> routeIds)
    {
        var existing = await _db.ZoneRoutes
            .Where(zr => zr.ZoneId == zoneId)
            .ToListAsync();

        _db.ZoneRoutes.RemoveRange(existing);

        foreach (var routeId in routeIds)
            _db.ZoneRoutes.Add(new ZoneRoute { ZoneId = zoneId, RouteId = routeId });

        await _db.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Zone zone)
    {
        zone.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
