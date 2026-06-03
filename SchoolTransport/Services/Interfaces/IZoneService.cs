using SchoolTransport.DTOs;

namespace SchoolTransport.Services.Interfaces;

public interface IZoneService
{
    Task<IEnumerable<ZoneDto>> GetAllAsync();
    Task<ZoneDto?> GetByIdAsync(int id);
    Task<ZoneDto> CreateAsync(ZoneRequest request);
    Task<bool> UpdateAsync(int id, ZoneRequest request);
    Task<bool> DeleteAsync(int id);
}
