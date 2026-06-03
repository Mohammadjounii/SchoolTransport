using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Models;

public class Student : AuditableEntity
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    public int ZoneId { get; set; }
    public Zone Zone { get; set; } = null!;

    public int? RouteId { get; set; }
    public Route? Route { get; set; }

    public bool NeedsResolution { get; set; } = false;
}