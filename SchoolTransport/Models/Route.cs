using System.ComponentModel.DataAnnotations;
using SchoolTransport.Enums;

namespace SchoolTransport.Models;

public class Route : AuditableEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public RouteDirection Direction { get; set; }

    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public bool IsActive { get; set; } = true;

    [Timestamp]
    public byte[]? RowVersion { get; set; }

    public ICollection<RouteStop> RouteStops { get; set; } = [];
    public ICollection<BusRouteAssignment> BusRouteAssignments { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
}
