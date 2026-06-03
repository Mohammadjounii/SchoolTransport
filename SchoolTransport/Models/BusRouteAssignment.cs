namespace SchoolTransport.Models;

public class BusRouteAssignment : AuditableEntity
{
    public int BusId { get; set; }
    public Bus Bus { get; set; } = null!;

    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }

    public bool IsActive { get; set; } = true;
}