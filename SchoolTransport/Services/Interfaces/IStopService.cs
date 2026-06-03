using SchoolTransport.DTOs;

namespace SchoolTransport.Services.Interfaces;

public interface IStopService
{
    Task<IEnumerable<StopDto>> GetAllAsync(string? search = null);
    Task<StopDto?> GetByIdAsync(int id);
    Task<StopDto> CreateAsync(StopRequest request);
    Task<bool> UpdateAsync(int id, StopRequest request);
    Task<bool> DeleteAsync(int id);
}
