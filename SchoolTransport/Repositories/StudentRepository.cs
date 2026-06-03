using Microsoft.EntityFrameworkCore;
using SchoolTransport.Data;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;

namespace SchoolTransport.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;
    public StudentRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Student>> GetAllAsync()
        => await _db.Students
            .Where(s => s.DeletedAt == null)
            .Include(s => s.Zone)
            .Include(s => s.Route)
            .OrderBy(s => s.FullName)
            .ToListAsync();

    public Task<Student?> GetByIdAsync(int id)
        => _db.Students
            .Where(s => s.Id == id && s.DeletedAt == null)
            .Include(s => s.Zone)
            .Include(s => s.Route)
            .FirstOrDefaultAsync();

    // Loads Zone.ZoneRoutes.Route so the service can explain WHY resolution is needed.
    public async Task<IEnumerable<Student>> GetNeedingResolutionAsync()
        => await _db.Students
            .Where(s => s.DeletedAt == null && s.NeedsResolution)
            .Include(s => s.Zone)
                .ThenInclude(z => z.ZoneRoutes)
                    .ThenInclude(zr => zr.Route)
            .OrderBy(s => s.FullName)
            .ToListAsync();

    public Task<Dictionary<int, int>> GetCountsByRouteAsync()
        => _db.Students
            .Where(s => s.DeletedAt == null && s.RouteId != null)
            .GroupBy(s => s.RouteId!.Value)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

    public Task<int> GetNeedingResolutionCountAsync()
        => _db.Students.CountAsync(s => s.DeletedAt == null && s.NeedsResolution);

    public async Task<Student> AddAsync(Student student)
    {
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return student;
    }

    public Task UpdateAsync(Student student) => _db.SaveChangesAsync();

    public async Task SoftDeleteAsync(Student student)
    {
        student.DeletedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }
}
