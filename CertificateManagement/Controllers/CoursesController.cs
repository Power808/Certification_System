using CertificateManagement.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrainingManagement.Data;
using TrainingManagement.Models;

namespace TrainingManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly TrainerDbContext _context;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(TrainerDbContext context, ILogger<CoursesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/courses
        [HttpGet]
        public async Task<ActionResult<List<CourseDto>>> GetAllCourses()
        {
            try
            {
                var courses = await _context.Courses
                    .AsNoTracking()
                    .Select(c => new CourseDto
                    {
                        CoursesID = c.CoursesID,
                        CourseName = c.CourseName
                    })
                    .OrderBy(c => c.CourseName)
                    .ToListAsync();

                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all courses");
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/courses/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CourseDto>> GetCourse(Guid id)
        {
            try
            {
                var course = await _context.Courses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CoursesID == id);

                if (course == null)
                {
                    _logger.LogWarning("Course {id} not found", id);
                    return NotFound($"Course {id} not found.");
                }

                var courseDto = new CourseDto
                {
                    CoursesID = course.CoursesID,
                    CourseName = course.CourseName
                };

                return Ok(courseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching course {id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/courses
        [HttpPost]
        public async Task<ActionResult<CourseDto>> CreateCourse([FromBody] CourseDto courseDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(courseDto.CourseName))
                {
                    return BadRequest("Course name is required.");
                }

                var course = new Courses
                {
                    CoursesID = Guid.NewGuid(),
                    CourseName = courseDto.CourseName.Trim()
                };

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                var resultDto = new CourseDto
                {
                    CoursesID = course.CoursesID,
                    CourseName = course.CourseName
                };

                return CreatedAtAction(nameof(GetCourse), new { id = course.CoursesID }, resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/courses/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CourseDto>> UpdateCourse(Guid id, [FromBody] CourseDto courseDto)
        {
            try
            {
                var course = await _context.Courses.FirstOrDefaultAsync(c => c.CoursesID == id);

                if (course == null)
                {
                    return NotFound($"Course {id} not found.");
                }

                if (string.IsNullOrWhiteSpace(courseDto.CourseName))
                {
                    return BadRequest("Course name is required.");
                }

                course.CourseName = courseDto.CourseName.Trim();
                await _context.SaveChangesAsync();

                var resultDto = new CourseDto
                {
                    CoursesID = course.CoursesID,
                    CourseName = course.CourseName
                };

                return Ok(resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course {id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/courses/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCourse(Guid id)
        {
            try
            {
                var course = await _context.Courses.FirstOrDefaultAsync(c => c.CoursesID == id);

                if (course == null)
                {
                    return NotFound($"Course {id} not found.");
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course {id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}