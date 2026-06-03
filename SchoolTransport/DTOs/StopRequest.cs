using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.DTOs;

public record StopRequest(
    [Required, MaxLength(150)] string Name,
    [Required, MaxLength(300)] string Address,
    [Range(-90, 90)] decimal Latitude,
    [Range(-180, 180)] decimal Longitude);
