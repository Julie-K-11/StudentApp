using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApplitacion1.DAL.Abstract;
using WebApplitacion1.DAL.Entities;

namespace WebApplitacion1.DAL.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private static readonly List<Student> _students = new()
        {
            new Student { Id = Guid.NewGuid(), FirstName = "Олексій",  LastName = "Коваль",    Age = 20, Group = "КН-21", Email = "koval@univ.ua",   GPA = 4.5 },
            new Student { Id = Guid.NewGuid(), FirstName = "Марія",    LastName = "Петрenko",   Age = 21, Group = "КН-21", Email = "petrenko@univ.ua", GPA = 4.8 },
            new Student { Id = Guid.NewGuid(), FirstName = "Іван",     LastName = "Сидоренко",  Age = 19, Group = "КН-22", Email = "sydor@univ.ua",    GPA = 3.9 },
            new Student { Id = Guid.NewGuid(), FirstName = "Анна",     LastName = "Мельник",    Age = 22, Group = "ІТ-31", Email = "melnyk@univ.ua",   GPA = 4.2 },
            new Student { Id = Guid.NewGuid(), FirstName = "Дмитро",   LastName = "Гриценко",   Age = 20, Group = "ІТ-31", Email = "grytsen@univ.ua",  GPA = 3.7 },
        };

        public Task<IEnumerable<Student>> GetAllAsync()
            => Task.FromResult<IEnumerable<Student>>(_students.ToList());

        public Task<Student?> GetByIdAsync(Guid id)
            => Task.FromResult(_students.FirstOrDefault(s => s.Id == id));

        public Task AddAsync(Student student)
        {
            _students.Add(student);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Student student)
        {
            var index = _students.FindIndex(s => s.Id == student.Id);
            if (index >= 0)
                _students[index] = student;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
                _students.Remove(student);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Student>> SearchByNameAsync(string name)
        {
            var result = _students
                .Where(s => s.FirstName.Contains(name, StringComparison.OrdinalIgnoreCase)
                         || s.LastName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
            return Task.FromResult<IEnumerable<Student>>(result);
        }
    }
}
