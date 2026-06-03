using SchoolTransport.Models;

namespace SchoolTransport.Repositories.Interfaces;

public interface IBusRepository
{
    Task<IEnumerable<Bus>> GetAllAsync();
    Task<Bus?> GetByIdAsync(int id);
    Task<bool> IsPlateNumberTakenAsync(string plateNumber, int? excludeId = null);
    Task<Bus> AddAsync(Bus bus);
    Task UpdateAsync(Bus bus);
    Task SoftDeleteAsync(Bus bus);
}
