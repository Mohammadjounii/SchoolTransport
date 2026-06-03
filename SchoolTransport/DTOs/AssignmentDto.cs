using SchoolTransport.Enums;

namespace SchoolTransport.DTOs;

public record AssignmentDto(
    int Id,
    int BusId,
    string BusPlateNumber,
    int RouteId,
    string RouteName,
    RouteDirection RouteDirection,
    DateTime AssignedAt,
    DateTime? EndedAt,
    bool IsActive);
