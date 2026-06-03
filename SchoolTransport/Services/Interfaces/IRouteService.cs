using SchoolTransport.DTOs;

namespace SchoolTransport.Services.Interfaces;

public interface IRouteService
{
    Task<IEnumerable<RouteDto>> GetAllAsync();
    Task<RouteDto?> GetByIdAsync(int id);
    Task<RouteDto> CreateAsync(RouteRequest request);
    Task<bool> UpdateAsync(int id, RouteRequest request);
    Task<bool> DeleteAsync(int id);
    Task AddStopAsync(int routeId, int stopId, int stopOrder);
    Task RemoveStopAsync(int routeId, int stopId);
    Task SetStopsAsync(int routeId, IEnumerable<StopOrderItem> stops);
}
