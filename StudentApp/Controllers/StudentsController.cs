using Microsoft.AspNetCore.Mvc;
using WebApplication1.Abstract;
using WebApplication1.Model;
using WebApplication1.Abstract;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class StudentsController : ControllerBase
    {
        private readonly IStudentServer _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentServer studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetAll([FromQuery] string? sortBy = null)
        {
            _logger.LogInformation("GET /api/students викликано");
            var students = await _studentService.GetAllAsync(sortBy);
            return Ok(students);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<StudentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<StudentDto>>> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Параметр пошуку 'name' є обов'язковим.");

            var students = await _studentService.SearchByNameAsync(name);
            return Ok(students);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentDto>> GetById(Guid id)
        {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Студента з Id {Id} не знайдено", id);
                return NotFound($"Студента з Id '{id}' не знайдено.");
            }
            return Ok(student);
        }

        [HttpPost]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<StudentDto>> Create([FromBody] CreateStudentDto dto)
        {
            var created = await _studentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(StudentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentDto>> Update(Guid id, [FromBody] UpdateStudentDto dto)
        {
            var updated = await _studentService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound($"Студента з Id '{id}' не знайдено.");

            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _studentService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"Студента з Id '{id}' не знайдено.");

            return NoContent();
        }
    }
}
