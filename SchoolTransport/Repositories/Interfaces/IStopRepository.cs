using SchoolTransport.Models;

namespace SchoolTransport.Repositories.Interfaces;

public interface IStopRepository
{
    Task<IEnumerable<Stop>> GetAllAsync(string? search = null);
    Task<Stop?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<Stop> AddAsync(Stop stop);
    Task UpdateAsync(Stop stop);
    Task SoftDeleteAsync(Stop stop);
}
