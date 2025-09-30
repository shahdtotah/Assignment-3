using University.Core.DTOs;
using University.Core.Forms;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace University.Core.Services
{
    public interface ICourseService
    {
        Task<List<CourseDto>> GetAllAsync();
        Task<CourseDto> GetByIdAsync(int id);
        Task<CourseDto> CreateAsync(CreateCourseForm form);
        Task UpdateAsync(UpdateCourseForm form);
        Task DeleteAsync(int id);
    }
}
