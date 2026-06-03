using Microsoft.EntityFrameworkCore;
using SchoolTransport.Data;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;

namespace SchoolTransport.Repositories;

public class AssignmentRepository : IAssignmentRepository
{
    private readonly AppDbContext _db;
    public AssignmentRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<BusRouteAssignment>> GetAllAsync(bool activeOnly = true)
        => await _db.BusRouteAssignments
            .Where(a => a.DeletedAt == null && (!activeOnly || a.IsActive))
            .Include(a => a.Bus)
            .Include(a => a.Route)
            .OrderByDescending(a => a.AssignedAt)
            .ToListAsync();

    public async Task<BusRouteAssignment?> GetByIdAsync(int id)
        => await _db.BusRouteAssignments
            .Where(a => a.Id == id && a.DeletedAt == null)
            .Include(a => a.Bus)
            .Include(a => a.Route)
            .FirstOrDefaultAsync();

    // Loads Route so the caller can include the route name in conflict error messages.
    public Task<BusRouteAssignment?> GetActiveByBusIdAsync(int busId)
        => _db.BusRouteAssignments
            .Include(a => a.Route)
            .FirstOrDefaultAsync(a =>
                a.BusId == busId &&
                a.IsActive &&
                a.DeletedAt == null);

    // Loads Bus so the caller can include the plate number in conflict error messages.
    public Task<BusRouteAssignment?> GetActiveByRouteIdAsync(int routeId)
        => _db.BusRouteAssignments
            .Include(a => a.Bus)
            .FirstOrDefaultAsync(a =>
                a.RouteId == routeId &&
                a.IsActive &&
                a.DeletedAt == null);

    public async Task<BusRouteAssignment> AddAsync(BusRouteAssignment assignment)
    {
        _db.BusRouteAssignments.Add(assignment);
        await _db.SaveChangesAsync();
        return assignment;
    }

    public Task UpdateAsync(BusRouteAssignment assignment) => _db.SaveChangesAsync();
}
