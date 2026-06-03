using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Dashboard;

public class IndexModel : PageModel
{
    private readonly IRouteService _routes;
    private readonly IAssignmentService _assignments;
    private readonly IBusService _buses;
    private readonly IStudentRepository _students;

    public IndexModel(
        IRouteService routes,
        IAssignmentService assignments,
        IBusService buses,
        IStudentRepository students)
    {
        _routes = routes;
        _assignments = assignments;
        _buses = buses;
        _students = students;
    }

    // Summary cards
    public int ActiveRouteCount { get; set; }
    public int AssignedRouteCount { get; set; }
    public int IdleBusCount { get; set; }
    public int UnresolvedStudentCount { get; set; }

    // Main table
    public IReadOnlyList<RouteRow> Routes { get; set; } = [];

    // Buses with Active status but no current assignment
    public IReadOnlyList<BusDto> IdleBuses { get; set; } = [];

    public async Task OnGetAsync()
    {
        var allRoutes      = (await _routes.GetAllAsync()).ToList();
        var activeRoutes   = allRoutes.Where(r => r.IsActive).ToList();
        var assignments    = (await _assignments.GetAllAsync(activeOnly: true)).ToList();
        var buses          = (await _buses.GetAllAsync()).ToList();
        var studentCounts  = await _students.GetCountsByRouteAsync();
        UnresolvedStudentCount = await _students.GetNeedingResolutionCountAsync();

        var assignedByRoute = assignments.ToDictionary(a => a.RouteId);
        var assignedBusIds  = assignments.Select(a => a.BusId).ToHashSet();

        ActiveRouteCount   = activeRoutes.Count;
        AssignedRouteCount = activeRoutes.Count(r => assignedByRoute.ContainsKey(r.Id));

        Routes = activeRoutes
            .Select(r => new RouteRow(
                r,
                assignedByRoute.GetValueOrDefault(r.Id),
                studentCounts.GetValueOrDefault(r.Id, 0)))
            .OrderBy(row => row.Route.Direction)
            .ThenBy(row => row.Route.StartTime)
            .ToList();

        IdleBuses = buses
            .Where(b => b.Status == BusStatus.Active && !assignedBusIds.Contains(b.Id))
            .OrderBy(b => b.PlateNumber)
            .ToList();

        IdleBusCount = IdleBuses.Count;
    }

    public record RouteRow(RouteDto Route, AssignmentDto? Assignment, int StudentCount)
    {
        public bool HasBus => Assignment is not null;
    }
}
