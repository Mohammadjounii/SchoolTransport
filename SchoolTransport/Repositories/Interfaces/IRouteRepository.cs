using SchoolTransport.Enums;
using SchoolTransport.Models;

namespace SchoolTransport.Repositories.Interfaces;

public interface IRouteRepository
{
    Task<IEnumerable<Route>> GetAllAsync();
    Task<Route?> GetByIdAsync(int id);
    Task<bool> ExistsWithSameKeyAsync(string name, RouteDirection direction, TimeOnly startTime, int? excludeId = null);
    Task<Route> AddAsync(Route route);
    Task UpdateAsync(Route route);
    Task SoftDeleteAsync(Route route);
    Task AddRouteStopAsync(RouteStop routeStop);
    Task<RouteStop?> GetRouteStopAsync(int routeId, int stopId);
    Task RemoveRouteStopAsync(RouteStop routeStop);
    Task ReplaceAllStopsAsync(int routeId, IEnumerable<(int StopId, int StopOrder)> stops);
}
