using SchoolTransport.DTOs;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Services;

public class BusService : IBusService
{
    private readonly IBusRepository _buses;
    public BusService(IBusRepository buses) => _buses = buses;

    public async Task<IEnumerable<BusDto>> GetAllAsync()
        => (await _buses.GetAllAsync()).Select(ToDto);

    public async Task<BusDto?> GetByIdAsync(int id)
    {
        var bus = await _buses.GetByIdAsync(id);
        return bus is null ? null : ToDto(bus);
    }

    public async Task<BusDto> CreateAsync(BusRequest request)
    {
        if (await _buses.IsPlateNumberTakenAsync(request.PlateNumber))
            throw new ArgumentException(
                $"Plate number '{request.PlateNumber}' is already registered.",
                nameof(request.PlateNumber));

        var bus = new Bus
        {
            PlateNumber = request.PlateNumber.Trim().ToUpperInvariant(),
            Capacity = request.Capacity,
            Status = request.Status
        };

        await _buses.AddAsync(bus);
        return ToDto(bus);
    }

    public async Task<bool> UpdateAsync(int id, BusRequest request)
    {
        var bus = await _buses.GetByIdAsync(id);
        if (bus is null) return false;

        if (await _buses.IsPlateNumberTakenAsync(request.PlateNumber, excludeId: id))
            throw new ArgumentException(
                $"Plate number '{request.PlateNumber}' is already registered.",
                nameof(request.PlateNumber));

        bus.PlateNumber = request.PlateNumber.Trim().ToUpperInvariant();
        bus.Capacity = request.Capacity;
        bus.Status = request.Status;

        await _buses.UpdateAsync(bus);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var bus = await _buses.GetByIdAsync(id);
        if (bus is null) return false;

        await _buses.SoftDeleteAsync(bus);
        return true;
    }

    private static BusDto ToDto(Bus b) => new(b.Id, b.PlateNumber, b.Capacity, b.Status);
}
