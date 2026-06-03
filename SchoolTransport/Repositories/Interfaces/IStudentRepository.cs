using SchoolTransport.Models;

namespace SchoolTransport.Repositories.Interfaces;

public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(int id);
    Task<IEnumerable<Student>> GetNeedingResolutionAsync();
    Task<Dictionary<int, int>> GetCountsByRouteAsync();
    Task<int> GetNeedingResolutionCountAsync();
    Task<Student> AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task SoftDeleteAsync(Student student);
}
