using Microsoft.AspNetCore.Mvc;
using University.Core.DTOs;
using University.Core.Forms;
using University.Core.Services;

namespace University.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IEnumerable<StudentDto>> GetAll() => await _service.GetAllAsync();

        [HttpGet("{id}")]
        public async Task<StudentDto?> GetById(int id) => await _service.GetByIdAsync(id);

        [HttpPost]
        public async Task<StudentDto> Create(CreateStudentForm form) => await _service.CreateAsync(form);

        [HttpPut("{id}")]
        public async Task Update(int id, UpdateStudentForm form) => await _service.UpdateAsync(id, form);

        [HttpDelete("{id}")]
        public async Task Delete(int id) => await _service.DeleteAsync(id);
    }
}

