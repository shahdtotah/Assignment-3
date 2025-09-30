using University.Data.Entities;

namespace University.Data.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(int id);
        Task<Course> AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(int id);

      
        Task<Course?> GetByNameAsync(string name);
    }
}
