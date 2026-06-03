using SchoolTransport.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.DTOs;

public record RouteRequest(
    [Required, MaxLength(100)] string Name,
    RouteDirection Direction,
    TimeOnly StartTime,
    TimeOnly EndTime,
    bool IsActive = true);
