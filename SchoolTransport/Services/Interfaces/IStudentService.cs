using SchoolTransport.DTOs;

namespace SchoolTransport.Services.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<StudentDto>> GetAllAsync();
    Task<StudentDto?> GetByIdAsync(int id);
    Task<IEnumerable<StudentDto>> GetNeedingResolutionAsync();
    Task<StudentDto> CreateAsync(StudentRequest request);
    Task<bool> ResolveAsync(int studentId, int routeId);
    Task<bool> DeleteAsync(int id);
}
