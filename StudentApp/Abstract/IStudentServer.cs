using WebApplication1.Model;

namespace WebApplication1.Abstract
{
    public interface IStudentServer
    {
        Task<IEnumerable<StudentDto>> GetAllAsync(string? sortBy = null);
        Task<StudentDto?> GetByIdAsync(Guid id);
        Task<StudentDto> CreateAsync(CreateStudentDto dto);
        Task<StudentDto?> UpdateAsync(Guid id, UpdateStudentDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<StudentDto>> SearchByNameAsync(string name);

    }
}
