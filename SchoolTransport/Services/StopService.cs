using SchoolTransport.DTOs;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Services;

public class StopService : IStopService
{
    private readonly IStopRepository _stops;
    public StopService(IStopRepository stops) => _stops = stops;

    public async Task<IEnumerable<StopDto>> GetAllAsync(string? search = null)
        => (await _stops.GetAllAsync(search)).Select(ToDto);

    public async Task<StopDto?> GetByIdAsync(int id)
    {
        var stop = await _stops.GetByIdAsync(id);
        return stop is null ? null : ToDto(stop);
    }

    public async Task<StopDto> CreateAsync(StopRequest request)
    {
        var stop = new Stop
        {
            Name = request.Name,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        await _stops.AddAsync(stop);
        return ToDto(stop);
    }

    public async Task<bool> UpdateAsync(int id, StopRequest request)
    {
        var stop = await _stops.GetByIdAsync(id);
        if (stop is null) return false;

        stop.Name = request.Name;
        stop.Address = request.Address;
        stop.Latitude = request.Latitude;
        stop.Longitude = request.Longitude;

        await _stops.UpdateAsync(stop);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var stop = await _stops.GetByIdAsync(id);
        if (stop is null) return false;

        await _stops.SoftDeleteAsync(stop);
        return true;
    }

    private static StopDto ToDto(Stop s)
        => new(s.Id, s.Name, s.Address, s.Latitude, s.Longitude);
}
