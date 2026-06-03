using SchoolTransport.DTOs;

namespace SchoolTransport.Services.Interfaces;

public interface IBusService
{
    Task<IEnumerable<BusDto>> GetAllAsync();
    Task<BusDto?> GetByIdAsync(int id);
    Task<BusDto> CreateAsync(BusRequest request);
    Task<bool> UpdateAsync(int id, BusRequest request);
    Task<bool> DeleteAsync(int id);
}
