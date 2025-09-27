using University.Core.DTOs;
using University.Core.Forms;

namespace University.Core.Services
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(int id);
        Task<StudentDto> CreateAsync(CreateStudentForm form);
        Task UpdateAsync(int id, UpdateStudentForm form);
        Task DeleteAsync(int id);
    }
}

