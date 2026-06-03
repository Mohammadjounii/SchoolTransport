using SchoolTransport.DTOs;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Services;

public class ZoneService : IZoneService
{
    private readonly IZoneRepository _zones;
    private readonly IRouteRepository _routes;

    public ZoneService(IZoneRepository zones, IRouteRepository routes)
    {
        _zones = zones;
        _routes = routes;
    }

    public async Task<IEnumerable<ZoneDto>> GetAllAsync()
        => (await _zones.GetAllAsync()).Select(ToDto);

    public async Task<ZoneDto?> GetByIdAsync(int id)
    {
        var zone = await _zones.GetByIdAsync(id);
        return zone is null ? null : ToDto(zone);
    }

    public async Task<ZoneDto> CreateAsync(ZoneRequest request)
    {
        if (await _zones.IsNameTakenAsync(request.Name))
            throw new ArgumentException(
                $"A zone named '{request.Name}' already exists.", nameof(request.Name));

        await ValidateRouteIdsAsync(request.RouteIds);

        var zone = new Zone { Name = request.Name.Trim() };
        await _zones.AddAsync(zone);

        if (request.RouteIds.Count > 0)
            await _zones.SetZoneRoutesAsync(zone.Id, request.RouteIds);

        // Reload to get navigation properties populated.
        return ToDto((await _zones.GetByIdAsync(zone.Id))!);
    }

    public async Task<bool> UpdateAsync(int id, ZoneRequest request)
    {
        var zone = await _zones.GetByIdAsync(id);
        if (zone is null) return false;

        if (await _zones.IsNameTakenAsync(request.Name, excludeId: id))
            throw new ArgumentException(
                $"A zone named '{request.Name}' already exists.", nameof(request.Name));

        await ValidateRouteIdsAsync(request.RouteIds);

        zone.Name = request.Name.Trim();
        await _zones.UpdateAsync(zone);
        await _zones.SetZoneRoutesAsync(id, request.RouteIds);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var zone = await _zones.GetByIdAsync(id);
        if (zone is null) return false;

        await _zones.SoftDeleteAsync(zone);
        return true;
    }

    private async Task ValidateRouteIdsAsync(IReadOnlyList<int> routeIds)
    {
        foreach (var routeId in routeIds)
        {
            var route = await _routes.GetByIdAsync(routeId);
            if (route is null || !route.IsActive)
                throw new ArgumentException(
                    $"Route ID {routeId} does not exist or is inactive.", nameof(routeIds));
        }
    }

    private static ZoneDto ToDto(Zone z) => new(
        z.Id,
        z.Name,
        z.ZoneRoutes
            .Where(zr => zr.Route != null)
            .Select(zr => new ZoneRouteInfo(
                zr.Route.Id,
                zr.Route.Name,
                zr.Route.Direction,
                zr.Route.IsActive))
            .ToList());
}
