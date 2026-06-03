using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Exceptions;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Services;

public class AssignmentService : IAssignmentService
{
    private readonly IAssignmentRepository _assignments;
    private readonly IBusRepository _buses;
    private readonly IRouteRepository _routes;

    public AssignmentService(
        IAssignmentRepository assignments,
        IBusRepository buses,
        IRouteRepository routes)
    {
        _assignments = assignments;
        _buses = buses;
        _routes = routes;
    }

    public async Task<IEnumerable<AssignmentDto>> GetAllAsync(bool activeOnly = true)
        => (await _assignments.GetAllAsync(activeOnly)).Select(ToDto);

    public async Task<AssignmentDto?> GetByIdAsync(int id)
    {
        var a = await _assignments.GetByIdAsync(id);
        return a is null ? null : ToDto(a);
    }

    public async Task<AssignmentDto> CreateAsync(AssignmentRequest request)
    {
        // --- Guard 1: bus must exist ---
        var bus = await _buses.GetByIdAsync(request.BusId)
            ?? throw new ArgumentException(
                $"Bus with ID {request.BusId} was not found.",
                nameof(request.BusId));

        // --- Guard 2: bus must be operational ---
        if (bus.Status != BusStatus.Active)
            throw new InvalidOperationException(
                $"Bus '{bus.PlateNumber}' cannot be assigned because its current status is '{bus.Status}'. " +
                $"Only buses with status 'Active' can be assigned to routes.");

        // --- Guard 3: route must exist ---
        var route = await _routes.GetByIdAsync(request.RouteId)
            ?? throw new ArgumentException(
                $"Route with ID {request.RouteId} was not found.",
                nameof(request.RouteId));

        // --- Guard 4: route must be active ---
        if (!route.IsActive)
            throw new InvalidOperationException(
                $"Route '{route.Name}' is currently inactive and cannot receive a bus assignment. " +
                $"Activate the route first.");

        // --- Conflict 1: bus already on another route ---
        var busConflict = await _assignments.GetActiveByBusIdAsync(request.BusId);
        if (busConflict is not null)
            throw new ConflictException(
                $"Bus '{bus.PlateNumber}' is already assigned to route '{busConflict.Route.Name}' " +
                $"(Assignment ID: {busConflict.Id}). " +
                $"Deactivate that assignment before creating a new one.");

        // --- Conflict 2: route already has a bus ---
        var routeConflict = await _assignments.GetActiveByRouteIdAsync(request.RouteId);
        if (routeConflict is not null)
            throw new ConflictException(
                $"Route '{route.Name}' already has bus '{routeConflict.Bus.PlateNumber}' assigned to it " +
                $"(Assignment ID: {routeConflict.Id}). " +
                $"Deactivate that assignment before creating a new one.");

        // --- All checks passed: create the assignment ---
        var assignment = new BusRouteAssignment
        {
            BusId = bus.Id,
            RouteId = route.Id,
            AssignedAt = DateTime.UtcNow,
            IsActive = true
        };

        await _assignments.AddAsync(assignment);

        // Build DTO from the objects already in memory; no second DB round-trip needed.
        return new AssignmentDto(
            assignment.Id,
            bus.Id,
            bus.PlateNumber,
            route.Id,
            route.Name,
            route.Direction,
            assignment.AssignedAt,
            assignment.EndedAt,
            assignment.IsActive);
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var assignment = await _assignments.GetByIdAsync(id);
        if (assignment is null) return false;

        if (!assignment.IsActive)
            throw new InvalidOperationException(
                $"Assignment {id} is already inactive (ended at {assignment.EndedAt:u}).");

        assignment.IsActive = false;
        assignment.EndedAt = DateTime.UtcNow;

        await _assignments.UpdateAsync(assignment);
        return true;
    }

    private static AssignmentDto ToDto(BusRouteAssignment a) => new(
        a.Id,
        a.BusId,
        a.Bus.PlateNumber,
        a.RouteId,
        a.Route.Name,
        a.Route.Direction,
        a.AssignedAt,
        a.EndedAt,
        a.IsActive);
}
