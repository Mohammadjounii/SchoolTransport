using System.ComponentModel.DataAnnotations;
using SchoolTransport.Enums;

namespace SchoolTransport.Models;

public class Bus : AuditableEntity
{
    [Required]
    [MaxLength(20)]
    public string PlateNumber { get; set; } = string.Empty;

    [Range(1, 200)]
    public int Capacity { get; set; }

    public BusStatus Status { get; set; } = BusStatus.Active;

    [Timestamp]
    public byte[]? RowVersion { get; set; }

    public ICollection<BusRouteAssignment> BusRouteAssignments { get; set; } = new List<BusRouteAssignment>();
}