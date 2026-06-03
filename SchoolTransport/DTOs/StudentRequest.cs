using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.DTOs;

public record StudentRequest(
    [Required, MaxLength(150)] string FullName,
    [Required, MaxLength(300)] string Address,
    [Range(1, int.MaxValue, ErrorMessage = "Please select a zone.")] int ZoneId);
