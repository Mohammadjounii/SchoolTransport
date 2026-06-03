using Microsoft.EntityFrameworkCore;
using SchoolTransport.Data;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;

namespace SchoolTransport.Repositories;

public class StopRepository : IStopRepository
{
    private readonly AppDbContext _db;
    public StopRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Stop>> GetAllAsync(string? search = null)
    {
        var q = _db.Stops
            .Where(s => s.DeletedAt == null)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => s.Name.Contains(search) || s.Address.Contains(search));

        return await q.OrderBy(s => s.Name).ToListAsync();
    }

    public async Task<Stop?> GetByIdAsync(int id)
        => await _db.Stops.FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);

    public Task<bool> ExistsAsync(int id)
        => _db.Stops.AnyAsync(s => s.Id == id && s.DeletedAt == null);

    public async Task<Stop> AddAsync(Stop stop)
    {
        _db.Stops.Add(stop);
        await _db.SaveChangesAsync();
        return stop;
    }

    public Task UpdateAsync(Stop stop)
        => _db.SaveChangesAsync();

    public async Task SoftDeleteAsync(Stop stop)
    {
        stop.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
