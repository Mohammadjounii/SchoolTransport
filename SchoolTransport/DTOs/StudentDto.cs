namespace SchoolTransport.DTOs;

public record StudentDto(
    int Id,
    string FullName,
    string Address,
    int ZoneId,
    string ZoneName,
    int? RouteId,
    string? RouteName,
    bool NeedsResolution,
    string? ResolutionNote);
