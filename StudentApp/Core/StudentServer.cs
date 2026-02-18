using WebApplication1.Abstract;
using WebApplication1.Model;
using WebApplitacion1.DAL.Abstract;
using WebApplitacion1.DAL.Entities;

namespace WebApplication1.Core
{
    public class StudentServer : IStudentServer
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentServer> _logger;

        public StudentServer(IStudentRepository repository, ILogger<StudentServer> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync(string? sortBy = null)
        {
            _logger.LogInformation("Отримання всіх студентів. Сортування: {SortBy}", sortBy ?? "none");

            var students = await _repository.GetAllAsync();

            students = sortBy?.ToLower() switch
            {
                "age" => students.OrderBy(s => s.Age),
                "age_desc" => students.OrderByDescending(s => s.Age),
                "group" => students.OrderBy(s => s.Group),
                "group_desc" => students.OrderByDescending(s => s.Group),
                "gpa" => students.OrderByDescending(s => s.GPA),
                "name" => students.OrderBy(s => s.LastName).ThenBy(s => s.FirstName),
                _ => students
            };

            return students.Select(MapToDto);
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Отримання студента з Id: {Id}", id);
            var student = await _repository.GetByIdAsync(id);
            return student == null ? null : MapToDto(student);
        }

        public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
        {
            _logger.LogInformation("Створення нового студента: {FirstName} {LastName}", dto.FirstName, dto.LastName);

            var student = new Student
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Age = dto.Age,
                Group = dto.Group,
                Email = dto.Email,
                GPA = dto.GPA
            };

            await _repository.AddAsync(student);
            _logger.LogInformation("Студента створено з Id: {Id}", student.Id);

            return MapToDto(student);
        }

        public async Task<StudentDto?> UpdateAsync(Guid id, UpdateStudentDto dto)
        {
            _logger.LogInformation("Оновлення студента з Id: {Id}", id);

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Студента з Id {Id} не знайдено", id);
                return null;
            }

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Age = dto.Age;
            existing.Group = dto.Group;
            existing.Email = dto.Email;
            existing.GPA = dto.GPA;

            await _repository.UpdateAsync(existing);
            return MapToDto(existing);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation("Видалення студента з Id: {Id}", id);

            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
            {
                _logger.LogWarning("Студента з Id {Id} не знайдено для видалення", id);
                return false;
            }

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<StudentDto>> SearchByNameAsync(string name)
        {
            _logger.LogInformation("Пошук студентів за іменем: {Name}", name);
            var students = await _repository.SearchByNameAsync(name);
            return students.Select(MapToDto);
        }

        private static StudentDto MapToDto(Student s) => new()
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Age = s.Age,
            Group = s.Group,
            Email = s.Email,
            GPA = s.GPA
        };
    }
}
