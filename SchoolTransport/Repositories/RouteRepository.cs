using Microsoft.EntityFrameworkCore;
using SchoolTransport.Data;
using SchoolTransport.Enums;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;

namespace SchoolTransport.Repositories;

public class RouteRepository : IRouteRepository
{
    private readonly AppDbContext _db;
    public RouteRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Route>> GetAllAsync()
        => await _db.Routes
            .Where(r => r.DeletedAt == null)
            .Include(r => r.RouteStops.Where(rs => rs.DeletedAt == null))
                .ThenInclude(rs => rs.Stop)
            .OrderBy(r => r.Name)
            .ToListAsync();

    public async Task<Route?> GetByIdAsync(int id)
        => await _db.Routes
            .Where(r => r.Id == id && r.DeletedAt == null)
            .Include(r => r.RouteStops.Where(rs => rs.DeletedAt == null))
                .ThenInclude(rs => rs.Stop)
            .FirstOrDefaultAsync();

    public Task<bool> ExistsWithSameKeyAsync(string name, RouteDirection direction, TimeOnly startTime, int? excludeId = null)
        => _db.Routes.AnyAsync(r =>
            r.DeletedAt == null &&
            r.Name == name &&
            r.Direction == direction &&
            r.StartTime == startTime &&
            (excludeId == null || r.Id != excludeId));

    public async Task<Route> AddAsync(Route route)
    {
        _db.Routes.Add(route);
        await _db.SaveChangesAsync();
        return route;
    }

    public Task UpdateAsync(Route route) => _db.SaveChangesAsync();

    public async Task SoftDeleteAsync(Route route)
    {
        route.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task AddRouteStopAsync(RouteStop routeStop)
    {
        _db.RouteStops.Add(routeStop);
        await _db.SaveChangesAsync();
    }

    public Task<RouteStop?> GetRouteStopAsync(int routeId, int stopId)
        => _db.RouteStops.FirstOrDefaultAsync(rs =>
            rs.RouteId == routeId &&
            rs.StopId == stopId &&
            rs.DeletedAt == null);

    public async Task RemoveRouteStopAsync(RouteStop routeStop)
    {
        _db.RouteStops.Remove(routeStop);
        await _db.SaveChangesAsync();
    }

    public async Task ReplaceAllStopsAsync(int routeId, IEnumerable<(int StopId, int StopOrder)> stops)
    {
        var existing = await _db.RouteStops
            .Where(rs => rs.RouteId == routeId && rs.DeletedAt == null)
            .ToListAsync();

        _db.RouteStops.RemoveRange(existing);

        foreach (var (stopId, stopOrder) in stops)
        {
            _db.RouteStops.Add(new RouteStop
            {
                RouteId = routeId,
                StopId = stopId,
                StopOrder = stopOrder
            });
        }

        await _db.SaveChangesAsync();
    }
}
