using SchoolTransport.Models;

namespace SchoolTransport.Repositories.Interfaces;

public interface IZoneRepository
{
    Task<IEnumerable<Zone>> GetAllAsync();
    Task<Zone?> GetByIdAsync(int id);
    Task<bool> IsNameTakenAsync(string name, int? excludeId = null);
    Task<bool> ExistsAsync(int id);
    Task<Zone> AddAsync(Zone zone);
    Task UpdateAsync(Zone zone);
    Task SetZoneRoutesAsync(int zoneId, IEnumerable<int> routeIds);
    Task SoftDeleteAsync(Zone zone);
}
