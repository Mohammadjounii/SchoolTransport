using SchoolTransport.DTOs;

namespace SchoolTransport.Services.Interfaces;

public interface IAssignmentService
{
    Task<IEnumerable<AssignmentDto>> GetAllAsync(bool activeOnly = true);
    Task<AssignmentDto?> GetByIdAsync(int id);
    Task<AssignmentDto> CreateAsync(AssignmentRequest request);
    Task<bool> DeactivateAsync(int id);
}
