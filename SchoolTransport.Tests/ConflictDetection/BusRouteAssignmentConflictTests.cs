using Moq;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Exceptions;
using SchoolTransport.Models;
using SchoolTransport.Repositories.Interfaces;
using SchoolTransport.Services;

namespace SchoolTransport.Tests.ConflictDetection;

/// <summary>
/// Task 10 — Conflict scenario test cases.
/// Verifies that AssignmentService blocks every invalid assignment
/// at the application layer before touching the database.
/// </summary>
public class BusRouteAssignmentConflictTests
{
    // ── Shared fixtures ───────────────────────────────────────────────────────

    private static Bus ActiveBus(int id = 1) => new()
    {
        Id = id, PlateNumber = $"BUS-{id:000}", Capacity = 40, Status = BusStatus.Active
    };

    private static Bus MaintenanceBus(int id = 2) => new()
    {
        Id = id, PlateNumber = $"BUS-{id:000}", Capacity = 40, Status = BusStatus.Maintenance
    };

    private static Bus RetiredBus(int id = 3) => new()
    {
        Id = id, PlateNumber = $"BUS-{id:000}", Capacity = 40, Status = BusStatus.Retired
    };

    private static Route ActiveRoute(int id = 1) => new()
    {
        Id = id, Name = $"Route-{id}", Direction = RouteDirection.Morning,
        StartTime = new TimeOnly(7, 0), EndTime = new TimeOnly(8, 0), IsActive = true
    };

    private static Route InactiveRoute(int id = 2) => new()
    {
        Id = id, Name = $"Route-{id}", Direction = RouteDirection.Afternoon,
        StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 0), IsActive = false
    };

    private static BusRouteAssignment ExistingAssignment(int busId, int routeId) => new()
    {
        Id = 99, BusId = busId, RouteId = routeId,
        Bus = ActiveBus(busId), Route = ActiveRoute(routeId),
        IsActive = true, AssignedAt = DateTime.UtcNow
    };

    private static AssignmentService Build(
        Mock<IAssignmentRepository> a,
        Mock<IBusRepository> b,
        Mock<IRouteRepository> r) => new(a.Object, b.Object, r.Object);

    // ── TC-01  Bus ID does not exist ──────────────────────────────────────────

    [Fact]
    public async Task TC01_BusNotFound_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(99)).ReturnsAsync((Bus?)null);

        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(99, 1)));

        Assert.Contains("99", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-02  Bus status is Maintenance ──────────────────────────────────────

    [Fact]
    public async Task TC02_BusInMaintenance_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(MaintenanceBus(2));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(2, 1)));

        Assert.Contains("Maintenance", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-03  Bus status is Retired ──────────────────────────────────────────

    [Fact]
    public async Task TC03_BusRetired_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(RetiredBus(3));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(3, 1)));

        Assert.Contains("Retired", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-04  Route ID does not exist ────────────────────────────────────────

    [Fact]
    public async Task TC04_RouteNotFound_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveBus(1));
        routes.Setup(x => x.GetByIdAsync(99)).ReturnsAsync((Route?)null);

        var ex = await Assert.ThrowsAsync<ArgumentException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(1, 99)));

        Assert.Contains("99", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-05  Route is inactive ──────────────────────────────────────────────

    [Fact]
    public async Task TC05_RouteInactive_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveBus(1));
        routes.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(InactiveRoute(2));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(1, 2)));

        Assert.Contains("inactive", ex.Message, StringComparison.OrdinalIgnoreCase);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-06  Bus already assigned to another route ──────────────────────────

    [Fact]
    public async Task TC06_BusAlreadyAssigned_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveBus(1));
        routes.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(ActiveRoute(2));
        // Bus 1 is already on Route 1
        assigns.Setup(x => x.GetActiveByBusIdAsync(1)).ReturnsAsync(ExistingAssignment(1, 1));

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(1, 2)));

        Assert.Contains("BUS-001", ex.Message);
        Assert.Contains("Route-1", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-07  Route already has a different bus ──────────────────────────────

    [Fact]
    public async Task TC07_RouteAlreadyHasBus_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(2)).ReturnsAsync(ActiveBus(2));
        routes.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveRoute(1));
        assigns.Setup(x => x.GetActiveByBusIdAsync(2)).ReturnsAsync((BusRouteAssignment?)null);
        // Route 1 is already occupied by Bus 1
        assigns.Setup(x => x.GetActiveByRouteIdAsync(1)).ReturnsAsync(ExistingAssignment(1, 1));

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(2, 1)));

        Assert.Contains("Route-1", ex.Message);
        Assert.Contains("BUS-001", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-08  Re-assigning the same bus to the same route it already serves ──

    [Fact]
    public async Task TC08_SameBusSameRoute_Blocked()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveBus(1));
        routes.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveRoute(1));
        assigns.Setup(x => x.GetActiveByBusIdAsync(1)).ReturnsAsync(ExistingAssignment(1, 1));

        var ex = await Assert.ThrowsAsync<ConflictException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(1, 1)));

        Assert.Contains("BUS-001", ex.Message);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-09  All checks pass — assignment is created ────────────────────────

    [Fact]
    public async Task TC09_ValidRequest_AssignmentCreated()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        buses.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveBus(1));
        routes.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(ActiveRoute(1));
        assigns.Setup(x => x.GetActiveByBusIdAsync(1)).ReturnsAsync((BusRouteAssignment?)null);
        assigns.Setup(x => x.GetActiveByRouteIdAsync(1)).ReturnsAsync((BusRouteAssignment?)null);
        assigns.Setup(x => x.AddAsync(It.IsAny<BusRouteAssignment>()))
               .ReturnsAsync((BusRouteAssignment a) => { a.Id = 10; return a; });

        var result = await Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(1, 1));

        Assert.Equal("BUS-001", result.BusPlateNumber);
        Assert.Equal("Route-1", result.RouteName);
        Assert.True(result.IsActive);
        assigns.Verify(x => x.AddAsync(It.IsAny<BusRouteAssignment>()), Times.Once);
    }

    // ── TC-10  Deactivate a non-existent assignment ───────────────────────────

    [Fact]
    public async Task TC10_DeactivateNotFound_ReturnsFalse()
    {
        var assigns = new Mock<IAssignmentRepository>();
        assigns.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((BusRouteAssignment?)null);

        var result = await Build(assigns, new Mock<IBusRepository>(), new Mock<IRouteRepository>())
            .DeactivateAsync(999);

        Assert.False(result);
        assigns.Verify(x => x.UpdateAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-11  Deactivate an already-inactive assignment ─────────────────────

    [Fact]
    public async Task TC11_DeactivateAlreadyInactive_Blocked()
    {
        var assigns = new Mock<IAssignmentRepository>();

        var inactive = new BusRouteAssignment
        {
            Id = 5, BusId = 1, Bus = ActiveBus(1),
            RouteId = 1, Route = ActiveRoute(1),
            IsActive = false, EndedAt = DateTime.UtcNow.AddDays(-1)
        };
        assigns.Setup(x => x.GetByIdAsync(5)).ReturnsAsync(inactive);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => Build(assigns, new Mock<IBusRepository>(), new Mock<IRouteRepository>())
                      .DeactivateAsync(5));

        assigns.Verify(x => x.UpdateAsync(It.IsAny<BusRouteAssignment>()), Times.Never);
    }

    // ── TC-12  Guard order: bus status checked before route lookup ────────────

    [Fact]
    public async Task TC12_GuardOrder_BusCheckedBeforeRoute()
    {
        var buses   = new Mock<IBusRepository>();
        var routes  = new Mock<IRouteRepository>();
        var assigns = new Mock<IAssignmentRepository>();

        // Bus is Retired AND route doesn't exist — bus error must surface first
        buses.Setup(x => x.GetByIdAsync(3)).ReturnsAsync(RetiredBus(3));
        routes.Setup(x => x.GetByIdAsync(99)).ReturnsAsync((Route?)null);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => Build(assigns, buses, routes).CreateAsync(new AssignmentRequest(3, 99)));

        Assert.Contains("Retired", ex.Message);
        routes.Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }
}
