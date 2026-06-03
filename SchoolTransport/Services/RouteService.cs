using SchoolTransport.DTOs;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Services;

public class RouteService : IRouteService
{
    private readonly IRouteRepository _routes;
    private readonly IStopRepository _stops;

    public RouteService(IRouteRepository routes, IStopRepository stops)
    {
        _routes = routes;
        _stops = stops;
    }

    public async Task<IEnumerable<RouteDto>> GetAllAsync()
        => (await _routes.GetAllAsync()).Select(ToDto);

    public async Task<RouteDto?> GetByIdAsync(int id)
    {
        var route = await _routes.GetByIdAsync(id);
        return route is null ? null : ToDto(route);
    }

    public async Task<RouteDto> CreateAsync(RouteRequest request)
    {
        if (await _routes.ExistsWithSameKeyAsync(request.Name, request.Direction, request.StartTime))
            throw new ArgumentException(
                "A route with the same name, direction, and start time already exists.",
                nameof(request.Name));

        var route = new Route
        {
            Name = request.Name,
            Direction = request.Direction,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            IsActive = request.IsActive
        };

        await _routes.AddAsync(route);
        return ToDto(route);
    }

    public async Task<bool> UpdateAsync(int id, RouteRequest request)
    {
        var route = await _routes.GetByIdAsync(id);
        if (route is null) return false;

        if (await _routes.ExistsWithSameKeyAsync(request.Name, request.Direction, request.StartTime, excludeId: id))
            throw new ArgumentException(
                "A route with the same name, direction, and start time already exists.",
                nameof(request.Name));

        route.Name = request.Name;
        route.Direction = request.Direction;
        route.StartTime = request.StartTime;
        route.EndTime = request.EndTime;
        route.IsActive = request.IsActive;

        await _routes.UpdateAsync(route);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var route = await _routes.GetByIdAsync(id);
        if (route is null) return false;

        await _routes.SoftDeleteAsync(route);
        return true;
    }

    public async Task AddStopAsync(int routeId, int stopId, int stopOrder)
    {
        var route = await _routes.GetByIdAsync(routeId)
            ?? throw new ArgumentException("Route not found.", nameof(routeId));

        if (!await _stops.ExistsAsync(stopId))
            throw new ArgumentException("Stop not found.", nameof(stopId));

        if (await _routes.GetRouteStopAsync(routeId, stopId) is not null)
            throw new ArgumentException("This stop is already assigned to the route.", nameof(stopId));

        if (route.RouteStops.Any(rs => rs.StopOrder == stopOrder))
            throw new ArgumentException($"Stop order {stopOrder} is already taken on this route.", nameof(stopOrder));

        await _routes.AddRouteStopAsync(new RouteStop
        {
            RouteId = routeId,
            StopId = stopId,
            StopOrder = stopOrder
        });
    }

    public async Task RemoveStopAsync(int routeId, int stopId)
    {
        var rs = await _routes.GetRouteStopAsync(routeId, stopId)
            ?? throw new ArgumentException("Stop is not assigned to this route.", nameof(stopId));

        await _routes.RemoveRouteStopAsync(rs);
    }

    public async Task SetStopsAsync(int routeId, IEnumerable<StopOrderItem> stops)
    {
        if (await _routes.GetByIdAsync(routeId) is null)
            throw new ArgumentException("Route not found.", nameof(routeId));

        var stopList = stops.ToList();

        var orders = stopList.Select(s => s.StopOrder).ToList();
        if (orders.Count != orders.Distinct().Count())
            throw new ArgumentException("Stop orders must be unique within a route.");

        foreach (var item in stopList)
        {
            if (!await _stops.ExistsAsync(item.StopId))
                throw new ArgumentException($"Stop {item.StopId} not found.");
        }

        await _routes.ReplaceAllStopsAsync(routeId, stopList.Select(s => (s.StopId, s.StopOrder)));
    }

    private static RouteDto ToDto(Route r) => new(
        r.Id,
        r.Name,
        r.Direction,
        r.StartTime,
        r.EndTime,
        r.IsActive,
        r.RouteStops
            .OrderBy(rs => rs.StopOrder)
            .Select(rs => new RouteStopDto(rs.StopId, rs.Stop.Name, rs.Stop.Address, rs.StopOrder))
            .ToList());
}
