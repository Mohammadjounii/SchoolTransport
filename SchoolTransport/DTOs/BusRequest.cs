using SchoolTransport.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.DTOs;

public record BusRequest(
    [Required, MaxLength(20)] string PlateNumber,
    [Range(1, 200)] int Capacity,
    BusStatus Status);
