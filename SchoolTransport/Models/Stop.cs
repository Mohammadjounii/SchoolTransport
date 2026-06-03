using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Models;

public class Stop : AuditableEntity
{
    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }

    public ICollection<RouteStop> RouteStops { get; set; } = [];
}
