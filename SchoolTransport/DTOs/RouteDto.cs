using SchoolTransport.Enums;

namespace SchoolTransport.DTOs;

public record RouteDto(
    int Id,
    string Name,
    RouteDirection Direction,
    TimeOnly StartTime,
    TimeOnly EndTime,
    bool IsActive,
    IReadOnlyList<RouteStopDto> Stops);
