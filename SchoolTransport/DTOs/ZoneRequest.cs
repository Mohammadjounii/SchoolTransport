using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.DTOs;

public record ZoneRequest(
    [Required, MaxLength(100)] string Name,
    IReadOnlyList<int> RouteIds);
