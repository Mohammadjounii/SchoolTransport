using SchoolTransport.Enums;

namespace SchoolTransport.DTOs;

public record ZoneRouteInfo(int Id, string Name, RouteDirection Direction, bool IsActive);

public record ZoneDto(int Id, string Name, IReadOnlyList<ZoneRouteInfo> Routes);
