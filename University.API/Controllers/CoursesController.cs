using Microsoft.AspNetCore.Mvc;
using University.Core.DTOs;
using University.Core.Forms;
using University.Core.Services;
using University.Core.Exceptions;
using University.Core.Validators;

namespace University.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(ICourseService courseService, ILogger<CoursesController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CourseDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("GET /courses/{Id} called", id);
            var course = await _courseService.GetByIdAsync(id);
            return Ok(course);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CourseDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CreateCourseForm form)
        {
            _logger.LogInformation("POST /courses called");
            var course = await _courseService.CreateAsync(form);
            return Ok(course);
        }

        [HttpPut]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update([FromBody] UpdateCourseForm form)
        {
            _logger.LogInformation("PUT /courses called");
            await _courseService.UpdateAsync(form);
            return Ok();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("DELETE /courses/{Id} called", id);
            await _courseService.DeleteAsync(id);
            return Ok();
        }
    }
}
