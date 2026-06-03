using SchoolTransport.DTOs;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _students;
    private readonly IZoneRepository _zones;
    private readonly IRouteRepository _routes;

    public StudentService(IStudentRepository students, IZoneRepository zones, IRouteRepository routes)
    {
        _students = students;
        _zones = zones;
        _routes = routes;
    }

    public async Task<IEnumerable<StudentDto>> GetAllAsync()
        => (await _students.GetAllAsync()).Select(ToDto);

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var s = await _students.GetByIdAsync(id);
        return s is null ? null : ToDto(s);
    }

    public async Task<IEnumerable<StudentDto>> GetNeedingResolutionAsync()
        => (await _students.GetNeedingResolutionAsync()).Select(ToDtoWithResolutionNote);

    public async Task<StudentDto> CreateAsync(StudentRequest request)
    {
        var zone = await _zones.GetByIdAsync(request.ZoneId)
            ?? throw new ArgumentException("Zone not found.", nameof(request.ZoneId));

        var student = new Student
        {
            FullName = request.FullName.Trim(),
            Address = request.Address.Trim(),
            ZoneId = request.ZoneId
        };

        TryAutoAssign(student, zone);

        await _students.AddAsync(student);
        return ToDto(student, zone.Name, student.Route?.Name);
    }

    public async Task<bool> ResolveAsync(int studentId, int routeId)
    {
        var student = await _students.GetByIdAsync(studentId);
        if (student is null) return false;

        var route = await _routes.GetByIdAsync(routeId)
            ?? throw new ArgumentException("Route not found.", nameof(routeId));

        if (!route.IsActive)
            throw new InvalidOperationException($"Route '{route.Name}' is inactive and cannot be assigned.");

        student.RouteId = route.Id;
        student.NeedsResolution = false;
        await _students.UpdateAsync(student);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _students.GetByIdAsync(id);
        if (student is null) return false;

        await _students.SoftDeleteAsync(student);
        return true;
    }

    // --- auto-assignment -------------------------------------------------------

    private static void TryAutoAssign(Student student, Zone zone)
    {
        var activeRoutes = zone.ZoneRoutes
            .Where(zr => zr.Route is { IsActive: true })
            .ToList();

        if (activeRoutes.Count == 1)
        {
            // Unambiguous — exactly one active route serves this zone.
            student.RouteId = activeRoutes[0].RouteId;
            student.NeedsResolution = false;
        }
        else
        {
            // 0 routes: no bus covers this area yet.
            // 2+ routes: ambiguous, admin must pick.
            student.RouteId = null;
            student.NeedsResolution = true;
        }
    }

    // --- DTO helpers -----------------------------------------------------------

    private static StudentDto ToDto(Student s)
        => ToDto(s, s.Zone?.Name ?? string.Empty, s.Route?.Name);

    private static StudentDto ToDto(Student s, string zoneName, string? routeName)
        => new(s.Id, s.FullName, s.Address, s.ZoneId, zoneName,
               s.RouteId, routeName, s.NeedsResolution, null);

    private static StudentDto ToDtoWithResolutionNote(Student s)
    {
        var zone = s.Zone;
        var activeRoutes = zone.ZoneRoutes
            .Where(zr => zr.Route is { IsActive: true })
            .ToList();

        string note = activeRoutes.Count switch
        {
            0 when zone.ZoneRoutes.Count == 0
                => $"Zone '{zone.Name}' has no routes assigned.",
            0   => $"Zone '{zone.Name}' has routes assigned but none are currently active.",
            _   => $"Zone '{zone.Name}' has {activeRoutes.Count} active routes — admin must choose one."
        };

        return new(s.Id, s.FullName, s.Address, s.ZoneId, zone.Name,
                   s.RouteId, s.Route?.Name, s.NeedsResolution, note);
    }
}
