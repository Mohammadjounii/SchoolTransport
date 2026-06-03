using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.DTOs;

public record AssignmentRequest(
    [Range(1, int.MaxValue)] int BusId,
    [Range(1, int.MaxValue)] int RouteId);
