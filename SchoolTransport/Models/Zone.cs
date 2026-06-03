using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Models;

public class Zone : AuditableEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<ZoneRoute> ZoneRoutes { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
}
