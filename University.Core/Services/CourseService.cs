
using University.Core.DTOs;
using University.Core.Exceptions;
using University.Core.Forms;
using University.Core.Validators;
using University.Data.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace University.Core.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<List<CourseDto>> GetAllAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            var dtos = new List<CourseDto>();
            foreach (var c in courses)
            {
                dtos.Add(new CourseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Weight = c.Weight
                });
            }
            return dtos;
        }

        public async Task<CourseDto> GetByIdAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Course with id {id} not found.");

            return new CourseDto
            {
                Id = course.Id,
                Name = course.Name,
                Weight = course.Weight
            };
        }

        public async Task<CourseDto> CreateAsync(CreateCourseForm form)
        {
            var validation = FormValidator.Validate(form);
            if (!validation.IsValid)
                throw new BusinessException(string.Join(", ", validation.Errors));

            var exists = await _courseRepository.GetByNameAsync(form.Name);
            if (exists != null)
                throw new BusinessException($"Course {form.Name} already exists.");

            var course = new Data.Entities.Course
            {
                Name = form.Name,
                Weight = form.Weight
            };

            var created = await _courseRepository.AddAsync(course);

            return new CourseDto
            {
                Id = created.Id,
                Name = created.Name,
                Weight = created.Weight
            };
        }

        public async Task UpdateAsync(UpdateCourseForm form)
        {
            var validation = FormValidator.Validate(form);
            if (!validation.IsValid)
                throw new BusinessException(string.Join(", ", validation.Errors));

            var course = await _courseRepository.GetByIdAsync(form.Id)
                ?? throw new NotFoundException($"Course with id {form.Id} not found.");

            course.Name = form.Name;
            course.Weight = form.Weight;

            await _courseRepository.UpdateAsync(course);
        }

        public async Task DeleteAsync(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Course with id {id} not found.");

            await _courseRepository.DeleteAsync(id);
        }
    }
}