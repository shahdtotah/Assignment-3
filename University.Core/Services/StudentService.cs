using University.Core.DTOs;
using University.Core.Forms;
using University.Data.Entities;
using University.Data.Repositories;

namespace University.Core.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<StudentDto>> GetAllAsync() =>
            (await _repository.GetAllAsync())
                .Select(s => new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email })
                .ToList();

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return null;
            return new StudentDto { Id = student.Id, Name = student.Name, Email = student.Email };
        }

        public async Task<StudentDto> CreateAsync(CreateStudentForm form)
        {
            var student = new Student { Name = form.Name, Email = form.Email };
            var created = await _repository.AddAsync(student);
            return new StudentDto { Id = created.Id, Name = created.Name, Email = created.Email };
        }

        public async Task UpdateAsync(int id, UpdateStudentForm form)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return;
            student.Name = form.Name;
            student.Email = form.Email;
            await _repository.UpdateAsync(student);
        }

        public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}
