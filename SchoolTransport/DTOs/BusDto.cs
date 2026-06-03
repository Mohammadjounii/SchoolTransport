using SchoolTransport.Enums;

namespace SchoolTransport.DTOs;

public record BusDto(int Id, string PlateNumber, int Capacity, BusStatus Status);
