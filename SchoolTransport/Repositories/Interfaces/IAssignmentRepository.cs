using SchoolTransport.Models;

namespace SchoolTransport.Repositories.Interfaces;

public interface IAssignmentRepository
{
    Task<IEnumerable<BusRouteAssignment>> GetAllAsync(bool activeOnly = true);
    Task<BusRouteAssignment?> GetByIdAsync(int id);
    Task<BusRouteAssignment?> GetActiveByBusIdAsync(int busId);
    Task<BusRouteAssignment?> GetActiveByRouteIdAsync(int routeId);
    Task<BusRouteAssignment> AddAsync(BusRouteAssignment assignment);
    Task UpdateAsync(BusRouteAssignment assignment);
}
