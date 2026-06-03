using Microsoft.EntityFrameworkCore;
using SchoolTransport.Data;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;

namespace SchoolTransport.Repositories;

public class BusRepository : IBusRepository
{
    private readonly AppDbContext _db;
    public BusRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Bus>> GetAllAsync()
        => await _db.Buses
            .Where(b => b.DeletedAt == null)
            .OrderBy(b => b.PlateNumber)
            .ToListAsync();

    public async Task<Bus?> GetByIdAsync(int id)
        => await _db.Buses.FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt == null);

    public Task<bool> IsPlateNumberTakenAsync(string plateNumber, int? excludeId = null)
        => _db.Buses.AnyAsync(b =>
            b.DeletedAt == null &&
            b.PlateNumber == plateNumber &&
            (excludeId == null || b.Id != excludeId));

    public async Task<Bus> AddAsync(Bus bus)
    {
        _db.Buses.Add(bus);
        await _db.SaveChangesAsync();
        return bus;
    }

    public Task UpdateAsync(Bus bus) => _db.SaveChangesAsync();

    public async Task SoftDeleteAsync(Bus bus)
    {
        bus.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
